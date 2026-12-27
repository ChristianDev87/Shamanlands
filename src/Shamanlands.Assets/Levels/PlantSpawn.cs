namespace Shamanlands.Assets.Levels;

/// <summary>A small plant of an original level.</summary>
public sealed class PlantSpawn
{
    /// <summary>Initializes the plant spawn.</summary>
    public PlantSpawn(int model, int column, int row)
    {
        Model = model;
        Column = column;
        Row = row;
    }

    /// <summary>Gets the scenery number of the original (M_SCENERY constants), 7 or 8.</summary>
    public int Model { get; }

    /// <summary>Gets the column of the cell.</summary>
    public int Column { get; }

    /// <summary>Gets the row of the cell, counted from north to south.</summary>
    public int Row { get; }
}
