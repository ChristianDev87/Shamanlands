namespace Shamanlands.Assets.Levels;

/// <summary>A person of an original level.</summary>
public sealed class PersonSpawn
{
    /// <summary>Initializes the person spawn.</summary>
    public PersonSpawn(int model, int tribe, int x, int y)
    {
        Model = model;
        Tribe = tribe;
        X = x;
        Y = y;
    }

    /// <summary>Gets the person number of the original (M_PERSON constants), 1 to 7.</summary>
    public int Model { get; }

    /// <summary>Gets the tribe index, 0 is the player and 255 is nobody.</summary>
    public int Tribe { get; }

    /// <summary>Gets the X position in <see cref="LevelMap.PositionUnitsPerCell"/>.</summary>
    public int X { get; }

    /// <summary>Gets the Y position in <see cref="LevelMap.PositionUnitsPerCell"/>.</summary>
    public int Y { get; }

    /// <summary>Number of the shaman.</summary>
    public const int ShamanModel = 7;
}
