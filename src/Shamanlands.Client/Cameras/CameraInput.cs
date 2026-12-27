using Godot;

namespace Shamanlands.Client.Cameras;

/// <summary>Reads the camera movement from keyboard and mouse.</summary>
internal sealed class CameraInput
{
    private const float ScreenEdgeSize = 2;

    private readonly Window _window;

    /// <summary>Initializes the input for a window.</summary>
    public CameraInput(Window window)
    {
        _window = window;
    }

    /// <summary>Returns the normalized movement direction relative to the camera, or zero.</summary>
    /// <param name="isEdgeScrollingEnabled">Whether the mouse moves the camera at the edges of the screen.</param>
    /// <param name="isGlobe">Whether the left and right keys move the camera instead of rotating it.</param>
    public Vector2 GetMovement(bool isEdgeScrollingEnabled, bool isGlobe)
    {
        bool isStrafing = isGlobe || Input.IsPhysicalKeyPressed(Key.Ctrl);
        bool left = Input.IsPhysicalKeyPressed(Key.A) || (isStrafing && Input.IsPhysicalKeyPressed(Key.Left));
        bool right = Input.IsPhysicalKeyPressed(Key.D) || (isStrafing && Input.IsPhysicalKeyPressed(Key.Right));
        bool forward = Input.IsPhysicalKeyPressed(Key.W) || Input.IsPhysicalKeyPressed(Key.Up);
        bool backward = Input.IsPhysicalKeyPressed(Key.S) || Input.IsPhysicalKeyPressed(Key.Down);
        Vector2 movement = new Vector2(GetAxis(left, right), GetAxis(forward, backward));
        if (isEdgeScrollingEnabled)
        {
            movement += GetEdgeScrolling();
        }

        return movement.Normalized();
    }

    /// <summary>Returns the rotation direction: 1 for left, -1 for right, or zero.</summary>
    public static float GetRotation()
    {
        bool isStrafing = Input.IsPhysicalKeyPressed(Key.Ctrl);
        bool left = Input.IsPhysicalKeyPressed(Key.Q) || (!isStrafing && Input.IsPhysicalKeyPressed(Key.Left));
        bool right = Input.IsPhysicalKeyPressed(Key.E) || (!isStrafing && Input.IsPhysicalKeyPressed(Key.Right));
        return GetAxis(right, left);
    }

    private Vector2 GetEdgeScrolling()
    {
        Vector2 mousePosition = _window.GetMousePosition();
        Rect2 screen = _window.GetVisibleRect();
        if (!_window.HasFocus() || !screen.Grow(1).HasPoint(mousePosition))
        {
            return Vector2.Zero;
        }

        return new Vector2(
            GetAxis(mousePosition.X < ScreenEdgeSize, mousePosition.X >= screen.Size.X - ScreenEdgeSize),
            GetAxis(mousePosition.Y < ScreenEdgeSize, mousePosition.Y >= screen.Size.Y - ScreenEdgeSize));
    }

    private static float GetAxis(bool negative, bool positive)
    {
        float value = 0;
        if (positive)
        {
            value += 1;
        }

        if (negative)
        {
            value -= 1;
        }

        return value;
    }
}
