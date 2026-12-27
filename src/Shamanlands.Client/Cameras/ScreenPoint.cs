using Godot;

namespace Shamanlands.Client.Cameras;

/// <summary>Position of a point of the world on the screen.</summary>
internal sealed class ScreenPoint
{
    /// <summary>Initializes the point.</summary>
    public ScreenPoint(Vector2 position, float pixelsPerCell)
    {
        Position = position;
        PixelsPerCell = pixelsPerCell;
    }

    /// <summary>Gets the position in pixels.</summary>
    public Vector2 Position { get; }

    /// <summary>Gets the size of a cell at this distance from the camera.</summary>
    public float PixelsPerCell { get; }
}
