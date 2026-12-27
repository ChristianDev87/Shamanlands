namespace Shamanlands.Assets.Levels;

/// <summary>A tree of an original level.</summary>
public sealed class TreeSpawn
{
    /// <summary>Initializes the tree spawn.</summary>
    public TreeSpawn(int model, int column, int row, int rotation)
    {
        Model = model;
        Column = column;
        Row = row;
        Rotation = rotation;
    }

    /// <summary>Gets the scenery number of the original (M_SCENERY constants), 1 to 6.</summary>
    public int Model { get; }

    /// <summary>Gets the column of the cell.</summary>
    public int Column { get; }

    /// <summary>Gets the row of the cell, counted from north to south.</summary>
    public int Row { get; }

    /// <summary>Gets the rotation in quarter turns, clockwise as seen from above.</summary>
    public int Rotation { get; }
}
