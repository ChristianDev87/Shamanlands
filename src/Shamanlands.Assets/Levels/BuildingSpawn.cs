namespace Shamanlands.Assets.Levels;

/// <summary>A building of an original level.</summary>
public sealed class BuildingSpawn
{
    /// <summary>Initializes the building spawn.</summary>
    public BuildingSpawn(int model, int tribe, int column, int row, int rotation)
    {
        Model = model;
        Tribe = tribe;
        Column = column;
        Row = row;
        Rotation = rotation;
    }

    /// <summary>Gets the building number of the original (M_BUILDING constants).</summary>
    public int Model { get; }

    /// <summary>Gets the tribe index, 255 is nobody.</summary>
    public int Tribe { get; }

    /// <summary>Gets the column of the cell in which the building is anchored.</summary>
    public int Column { get; }

    /// <summary>Gets the row of the cell in which the building is anchored, counted from north to south.</summary>
    public int Row { get; }

    /// <summary>Gets the rotation in quarter turns, clockwise as seen from above.</summary>
    public int Rotation { get; }
}
