namespace Shamanlands.Core.Simulation;

/// <summary>Something that happened at a position on the map.</summary>
public sealed class WorldEvent
{
    /// <summary>Initializes the event.</summary>
    public WorldEvent(WorldEventType type, int x, int y)
    {
        Type = type;
        X = x;
        Y = y;
    }

    /// <summary>Gets the type.</summary>
    public WorldEventType Type { get; }

    /// <summary>Gets the X position in map units.</summary>
    public int X { get; }

    /// <summary>Gets the Y position in map units.</summary>
    public int Y { get; }
}
