namespace Shamanlands.Assets.Levels;

/// <summary>Initial position of a shaman.</summary>
public sealed class ShamanSpawn
{
    /// <summary>Initializes the shaman spawn.</summary>
    public ShamanSpawn(int tribe, int x, int y)
    {
        Tribe = tribe;
        X = x;
        Y = y;
    }

    /// <summary>Gets the tribe index, 0 is the player.</summary>
    public int Tribe { get; }

    /// <summary>Gets the X position in <see cref="LevelMap.PositionUnitsPerCell"/>.</summary>
    public int X { get; }

    /// <summary>Gets the Y position in <see cref="LevelMap.PositionUnitsPerCell"/>.</summary>
    public int Y { get; }
}
