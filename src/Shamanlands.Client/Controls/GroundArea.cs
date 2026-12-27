using Godot;

namespace Shamanlands.Client.Controls;

/// <summary>A rectangle on the ground that is aligned with the camera.</summary>
internal sealed class GroundArea
{
    private readonly int _mapSize;

    /// <summary>Initializes the area between two opposite corners.</summary>
    /// <param name="start">The first corner on the map in cells.</param>
    /// <param name="end">The second corner.</param>
    /// <param name="right">The direction of two of its sides.</param>
    /// <param name="mapSize">Cells per side of the map.</param>
    public GroundArea(Vector2 start, Vector2 end, Vector2 right, int mapSize)
    {
        _mapSize = mapSize;
        Start = start;
        Right = right;
        Size = ToLocal(end);
    }

    /// <summary>Gets the first corner on the map in cells.</summary>
    public Vector2 Start { get; }

    /// <summary>Gets the direction of the x axis.</summary>
    public Vector2 Right { get; }

    /// <summary>Gets the offset to the opposite corner along both axes. It can be negative.</summary>
    public Vector2 Size { get; }

    /// <summary>Returns whether a position on the map is inside.</summary>
    public bool Contains(Vector2 position)
    {
        return new Rect2(Vector2.Zero, Size).Abs().HasPoint(ToLocal(position));
    }

    private Vector2 ToLocal(Vector2 position)
    {
        // The map wraps around, so the shorter way counts
        Vector2 half = new Vector2(_mapSize, _mapSize) / 2;
        Vector2 offset = (position - Start + half).PosMod(_mapSize) - half;
        return new Vector2(offset.Dot(Right), offset.Dot(Right.Orthogonal() * -1));
    }
}
