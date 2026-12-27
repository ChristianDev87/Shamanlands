using Godot;
using Shamanlands.Core;
using Shamanlands.Original;
using Shamanlands.Session;

namespace Shamanlands.View;

/// <summary>
/// Moves like the camera of the original: three levels of distance and behind them the globe. The arrows up and down
/// move it, left and right turn it, with Ctrl they move it sideways. In addition WASD, Q and E, the wheel and the edge
/// of the screen.
/// </summary>
internal sealed class PlayerCamera
{
    // Measured on the running original: the same speed in every level, at once when a key is pressed, and still again
    // about a tenth of a second after it is let go
    private const float CellsPerSecond = 14.8f;
    private const float SlowingDown = 40;
    private const float GlideSeconds = 0.6f;
    private static readonly float TurnPerSecond = Mathf.DegToRad(107);

    private const float TurnPerPixel = 0.005f;
    private const float DirectionSteps = 2048;

    // The mouse pushes when it is this close to the edge of the screen
    private const float Edge = 2;

    // The original measures everything on a screen with 480 lines
    private const float ScreenLines = 480;
    private const float ClosestSight = 1;
    private const float FurthestSight = 220;

    private readonly Window _window;
    private readonly Camera3D _eye = new();

    private IReadOnlyList<CameraLook> _levels = CameraLook.Substitutes;

    // One more than there are levels stands for the globe
    private int _level = 1;

    // Glides from one look to that of the current level
    private CameraLook _before;
    private CameraLook _look;
    private float _glided = 1;

    private Vector2 _target;
    private float _turn;
    private Vector2 _speed;
    private float _turnSpeed;
    private float _mapSize = 1;

    /// <summary>Puts itself into the window.</summary>
    public PlayerCamera(Window window)
    {
        _window = window;
        _look = _levels[_level];
        window.AddChild(_eye);
    }

    /// <summary>The point it looks at, at sea level.</summary>
    public Vector3 Target => new(_target.X, 0, _target.Y);

    /// <summary>The ground sinks by this times the squared distance from the target.</summary>
    public float Bend => _look.Bend;

    /// <summary>0 while one sees the land, 1 while one sees the globe, in between on the way there.</summary>
    public float GlobeShare { get; private set; }

    private bool IsOnGlobe => _level == _levels.Count;

    /// <summary>Takes over the levels of the original.</summary>
    public void UseLevels(IReadOnlyList<ViewLevel> levels)
    {
        _levels = [.. levels.Select(CameraLook.From)];
        _look = LookOfLevel();
    }

    /// <summary>From now on it moves over a map of this size, beginning here.</summary>
    public void BeginAt(CameraStart start, int mapSize)
    {
        _target = new Vector2(start.X, start.Y) / Terrain.CellSize;
        // The original turns clockwise, Godot the other way round
        _turn = -start.Direction * Mathf.Tau / DirectionSteps;
        _mapSize = mapSize;
        _speed = Vector2.Zero;
        _turnSpeed = 0;
    }

    /// <summary>Handles the wheel, turning with the mouse and the keys for the levels.</summary>
    public void OnInput(InputEvent input)
    {
        switch (input)
        {
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp }:
            case InputEventKey { Pressed: true, Echo: false, Keycode: Key.Plus or Key.KpAdd }:
                ChangeLevel(-1);
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown }:
            case InputEventKey { Pressed: true, Echo: false, Keycode: Key.Minus or Key.KpSubtract }:
                ChangeLevel(1);
                break;
            case InputEventMouseMotion motion when motion.ButtonMask.HasFlag(MouseButtonMask.Right) && !IsOnGlobe:
                _turn -= motion.Relative.X * TurnPerPixel;
                break;
        }
    }

    /// <summary>Follows the keys. Called before anything looks at where the camera is.</summary>
    public void Fly(float seconds)
    {
        Move(seconds);
        float step = seconds / GlideSeconds;
        _glided = Math.Min(_glided + step, 1);
        _look = _before.Towards(LookOfLevel(), _glided);
        GlobeShare = Math.Clamp(GlobeShare + (IsOnGlobe ? step : -step), 0, 1);
        LookAtTarget();
    }

    private CameraLook LookOfLevel() => _levels[Math.Min(_level, _levels.Count - 1)];

    private void ChangeLevel(int step)
    {
        int level = Math.Clamp(_level + step, 0, _levels.Count);
        if (level != _level)
        {
            _level = level;
            _before = _look;
            _glided = 0;
        }
    }

    private void Move(float seconds)
    {
        Vector2 pull = PullOfKeys() + PullOfEdge();
        float turn = TurnOfKeys();
        float kept = MathF.Exp(-seconds * SlowingDown);
        _speed = pull.IsZeroApprox() ? _speed * kept : pull.Normalized() * CellsPerSecond;
        _turnSpeed = turn == 0 ? _turnSpeed * kept : turn * TurnPerSecond;

        // The globe always has north at the top and does not turn
        _turn += IsOnGlobe ? 0 : _turnSpeed * seconds;
        _target += _speed.Rotated(IsOnGlobe ? 0 : -_turn) * seconds;
        // Whoever leaves the map comes in on the other side. Nobody notices, because the same land lies there
        _target = _target.PosMod(_mapSize);
    }

    private static Vector2 PullOfKeys()
    {
        bool isSideways = IsAnyPressed(Key.Ctrl);
        return new Vector2(
            Direction(
                IsAnyPressed(Key.D) || (isSideways && IsAnyPressed(Key.Right)),
                IsAnyPressed(Key.A) || (isSideways && IsAnyPressed(Key.Left))),
            Direction(IsAnyPressed(Key.S, Key.Down), IsAnyPressed(Key.W, Key.Up)));
    }

    private static float TurnOfKeys()
    {
        bool isSideways = IsAnyPressed(Key.Ctrl);
        return Direction(
            IsAnyPressed(Key.Q) || (!isSideways && IsAnyPressed(Key.Left)),
            IsAnyPressed(Key.E) || (!isSideways && IsAnyPressed(Key.Right)));
    }

    private Vector2 PullOfEdge()
    {
        Vector2 mouse = _window.GetMousePosition();
        Rect2 screen = _window.GetVisibleRect();
        if (!_window.HasFocus() || !screen.Grow(1).HasPoint(mouse))
        {
            return Vector2.Zero;
        }

        return new Vector2(
            Direction(mouse.X >= screen.Size.X - Edge, mouse.X < Edge),
            Direction(mouse.Y >= screen.Size.Y - Edge, mouse.Y < Edge));
    }

    private void LookAtTarget()
    {
        var ahead = new Vector3(-MathF.Sin(_turn), 0, -MathF.Cos(_turn));
        Vector3 away = Vector3.Up * MathF.Sin(_look.Tilt) - ahead * MathF.Cos(_look.Tilt);
        _eye.LookAtFromPosition(Target + away * _look.Distance, Target);
        // The lens is shifted, not the camera. Otherwise what is far away would end up in the wrong place
        float height = ScreenLines / _look.FocalLength * ClosestSight;
        var shift = new Vector2(0, _look.ShiftDown / ScreenLines * height);
        _eye.SetFrustum(height, shift, ClosestSight, FurthestSight);
    }

    private static bool IsAnyPressed(params ReadOnlySpan<Key> keys)
    {
        foreach (Key key in keys)
        {
            if (Input.IsPhysicalKeyPressed(key))
            {
                return true;
            }
        }

        return false;
    }

    // 1, 0 or -1
    private static float Direction(bool isForward, bool isBack) => (isForward ? 1 : 0) - (isBack ? 1 : 0);
}
