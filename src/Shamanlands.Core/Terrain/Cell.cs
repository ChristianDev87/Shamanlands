namespace Shamanlands.Core.Terrain;

/// <summary>Cell coordinates on the map. Also identifies the vertex at the upper left corner of the cell.</summary>
// A struct because the map generators create millions of cells
public readonly record struct Cell
{
    /// <summary>Initializes the cell.</summary>
    public Cell(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Gets the column.</summary>
    public int X { get; }

    /// <summary>Gets the row.</summary>
    public int Y { get; }

    /// <summary>Adds two cell coordinates.</summary>
    public static Cell operator +(Cell left, Cell right)
    {
        return new Cell(left.X + right.X, left.Y + right.Y);
    }

    /// <summary>Subtracts two cell coordinates.</summary>
    public static Cell operator -(Cell left, Cell right)
    {
        return new Cell(left.X - right.X, left.Y - right.Y);
    }
}
