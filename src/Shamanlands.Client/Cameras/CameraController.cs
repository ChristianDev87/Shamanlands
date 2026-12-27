using Godot;
using Shamanlands.Assets.Cameras;
using Shamanlands.Client.Rendering;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;

namespace Shamanlands.Client.Cameras;

/// <summary>
/// Camera with the movement and zoom levels of the original. The zoom level after the last one is the globe view.
/// </summary>
internal sealed class CameraController
{
    // Measured in the original
    private const float MovementSpeed = 14.8f;
    private const float RotationSpeed = 107 * Mathf.Pi / 180;
    private const float DecelerationRate = 40;
    private const float ZoomDuration = 0.6f;

    // Parts of the map per second
    private const float GlobeMovementSpeed = 0.28f;

    private const float MouseSensitivity = 0.005f;
    private const float ReferenceScreenHeight = 480;
    private const float NearPlane = 1;
    private const float FarPlane = 220;

    private readonly Camera3D _camera;
    private readonly CameraInput _input;

    private ZoomLevels _zoomLevels = new ZoomLevels();
    private int _zoomLevel = 1;
    private int _lastMapZoomLevel = 1;
    private CameraSettings _settings;
    private CameraSettings _previousSettings;
    private float _zoomProgress = 1;

    private Vector2 _target;
    private Vector2 _velocity;
    private float _yaw;
    private float _angularVelocity;
    private float _mapSize = 1;

    /// <summary>Adds the camera to the window.</summary>
    public CameraController(Window window)
    {
        _camera = new Camera3D();
        _input = new CameraInput(window);
        _settings = CurrentZoomSettings;
        _previousSettings = _settings;
        window.AddChild(_camera);
    }

    /// <summary>Gets the camera of the scene.</summary>
    public Camera3D Camera
    {
        get
        {
            return _camera;
        }
    }

    /// <summary>Gets or sets whether the mouse moves the camera at the edges of the screen.</summary>
    public bool IsEdgeScrollingEnabled { get; set; } = true;

    /// <summary>Gets the point at sea level that the camera looks at.</summary>
    public Vector3 Target
    {
        get
        {
            return new Vector3(_target.X, 0, _target.Y);
        }
    }

    /// <summary>Gets the current world curvature.</summary>
    public float Curvature
    {
        get
        {
            return _settings.Curvature;
        }
    }

    /// <summary>Gets the transition from the map view (0) to the globe view (1).</summary>
    public float GlobeTransition { get; private set; }

    /// <summary>Gets the direction to the right on the map.</summary>
    public Vector2 RightDirection
    {
        get
        {
            return Vector2.Right.Rotated(-_yaw);
        }
    }

    /// <summary>Gets the clockwise rotation from north in turns.</summary>
    public float Heading
    {
        get
        {
            return -_yaw / Mathf.Tau;
        }
    }

    /// <summary>
    /// Gets the movement of the last frame to the right (x) and backward (y), relative to the camera, in cells.
    /// </summary>
    public Vector2 LastMovement { get; private set; }

    /// <summary>Gets the distance from the camera target to the horizon in cells.</summary>
    public float HorizonDistance
    {
        get
        {
            if (_settings.Curvature <= 0)
            {
                return DrawDistance.Horizon;
            }

            // Tangent from the camera to the curved surface
            float height = MathF.Sin(_settings.Pitch) * _settings.Distance;
            float distance = MathF.Cos(_settings.Pitch) * _settings.Distance;
            float tangent = MathF.Sqrt(distance * distance + height / _settings.Curvature) - distance;
            return Math.Min(DrawDistance.Horizon, tangent);
        }
    }

    /// <summary>Gets the vertical screen position of the horizon from 0 (top) to 1 (bottom).</summary>
    public float HorizonPosition
    {
        get
        {
            float height = MathF.Sin(_settings.Pitch) * _settings.Distance;
            float distance = MathF.Cos(_settings.Pitch) * _settings.Distance;
            float horizon = HorizonDistance;
            float drop = height + _settings.Curvature * horizon * horizon;
            float elevation = -MathF.Atan(drop / (horizon + distance));
            float offsetFromCenter = MathF.Tan(elevation + _settings.Pitch) * _settings.FocalLength;
            return 0.5f + (_settings.VerticalOffset - offsetFromCenter) / ReferenceScreenHeight;
        }
    }

    private bool IsGlobeSelected
    {
        get
        {
            return _zoomLevel == _zoomLevels.Count;
        }
    }

    private CameraSettings CurrentZoomSettings
    {
        get
        {
            return _zoomLevels[Math.Min(_zoomLevel, _zoomLevels.Count - 1)];
        }
    }

    /// <summary>Applies the camera presets of the original.</summary>
    public void SetPresets(IReadOnlyList<CameraPreset> presets)
    {
        _zoomLevels = new ZoomLevels(presets);
        _settings = CurrentZoomSettings;
        _zoomProgress = 1;
    }

    /// <summary>Moves the camera to a position on a map.</summary>
    public void SetPose(CameraPose pose, int mapSize)
    {
        _mapSize = mapSize;
        _target = new Vector2(pose.X, pose.Y) / Heightmap.UnitsPerCell;
        _yaw = -pose.Heading * Mathf.Tau / CameraPose.HeadingUnitsPerTurn;
        _velocity = Vector2.Zero;
        _angularVelocity = 0;
        LastMovement = Vector2.Zero;
    }

    /// <summary>Handles zooming, the globe view and mouse rotation.</summary>
    public void HandleInput(InputEvent inputEvent)
    {
        switch (inputEvent)
        {
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp }:
            case InputEventKey { Pressed: true, Echo: false, Keycode: Key.Plus or Key.KpAdd }:
                SetZoomLevel(_zoomLevel - 1);
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown }:
            case InputEventKey { Pressed: true, Echo: false, Keycode: Key.Minus or Key.KpSubtract }:
                SetZoomLevel(_zoomLevel + 1);
                break;
            case InputEventKey { Pressed: true, Echo: false, Keycode: Key.Enter or Key.KpEnter }:
                ToggleGlobe();
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left or MouseButton.Right } button
                when IsGlobeSelected:
                LeaveGlobe(button.Position);
                break;
            case InputEventMouseMotion motion when motion.ButtonMask.HasFlag(MouseButtonMask.Middle) && !IsGlobeSelected:
                _yaw -= motion.Relative.X * MouseSensitivity;
                break;
        }
    }

    /// <summary>Updates movement and transitions.</summary>
    public void Update(float deltaTime)
    {
        UpdateMovement(deltaTime);
        UpdateZoom(deltaTime);
        UpdateCamera();
    }

    private void SetZoomLevel(int level)
    {
        int newLevel = Math.Clamp(level, 0, _zoomLevels.Count);
        if (newLevel != _zoomLevel)
        {
            if (!IsGlobeSelected)
            {
                _lastMapZoomLevel = _zoomLevel;
            }

            _zoomLevel = newLevel;
            _previousSettings = _settings;
            _zoomProgress = 0;
        }
    }

    private void ToggleGlobe()
    {
        if (IsGlobeSelected)
        {
            SetZoomLevel(_lastMapZoomLevel);
        }
        else
        {
            SetZoomLevel(_zoomLevels.Count);
        }
    }

    /// <summary>Returns to the map. A click on the globe also moves the camera to this point.</summary>
    private void LeaveGlobe(Vector2 screenPosition)
    {
        Vector2? offset = GlobeProjection.FindOffset(screenPosition, _camera.GetViewport().GetVisibleRect().Size, _mapSize);
        if (offset is not null)
        {
            _target = (_target + offset.Value).PosMod(_mapSize);
        }

        SetZoomLevel(_lastMapZoomLevel);
    }

    private void UpdateMovement(float deltaTime)
    {
        Vector2 movement = _input.GetMovement(IsEdgeScrollingEnabled, IsGlobeSelected);
        float rotation = CameraInput.GetRotation();
        float damping = MathF.Exp(-DecelerationRate * deltaTime);
        if (movement == Vector2.Zero)
        {
            _velocity *= damping;
        }
        else
        {
            _velocity = movement * GetMovementSpeed();
        }

        if (rotation == 0)
        {
            _angularVelocity *= damping;
        }
        else
        {
            _angularVelocity = rotation * RotationSpeed;
        }

        LastMovement = _velocity * deltaTime;

        // The globe view always shows north at the top
        if (IsGlobeSelected)
        {
            _target += _velocity * deltaTime;
        }
        else
        {
            _yaw += _angularVelocity * deltaTime;
            _target += _velocity.Rotated(-_yaw) * deltaTime;
        }

        _target = _target.PosMod(_mapSize);
    }

    private float GetMovementSpeed()
    {
        if (IsGlobeSelected)
        {
            return GlobeMovementSpeed * _mapSize;
        }

        return MovementSpeed;
    }

    private void UpdateZoom(float deltaTime)
    {
        float step = deltaTime / ZoomDuration;
        float targetTransition = 0;
        if (IsGlobeSelected)
        {
            targetTransition = 1;
        }

        GlobeTransition = Mathf.MoveToward(GlobeTransition, targetTransition, step);
        if (_zoomProgress < 1)
        {
            _zoomProgress = Math.Min(_zoomProgress + step, 1);
            _settings = Interpolate(_previousSettings, CurrentZoomSettings, _zoomProgress);
        }
    }

    private void UpdateCamera()
    {
        Vector3 forward = new Vector3(-MathF.Sin(_yaw), 0, -MathF.Cos(_yaw));
        Vector3 offset = Vector3.Up * MathF.Sin(_settings.Pitch) - forward * MathF.Cos(_settings.Pitch);
        _camera.LookAtFromPosition(Target + offset * _settings.Distance, Target);

        // Off-center projection: the target is not at the screen center
        float frustumHeight = ReferenceScreenHeight / _settings.FocalLength * NearPlane;
        float frustumOffset = _settings.VerticalOffset / ReferenceScreenHeight * frustumHeight;
        _camera.SetFrustum(frustumHeight, new Vector2(0, frustumOffset), NearPlane, FarPlane);
    }

    private static CameraSettings Interpolate(CameraSettings from, CameraSettings to, float weight)
    {
        return new CameraSettings(
        Mathf.Lerp(from.Pitch, to.Pitch, weight),
        Mathf.Lerp(from.FocalLength, to.FocalLength, weight),
        Mathf.Lerp(from.Curvature, to.Curvature, weight),
        Mathf.Lerp(from.Distance, to.Distance, weight),
        Mathf.Lerp(from.VerticalOffset, to.VerticalOffset, weight));
    }
}
