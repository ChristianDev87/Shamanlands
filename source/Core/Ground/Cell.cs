namespace Shamanlands.Core;

/// <summary>Column and row on the map. Also names the corner at the upper left of this cell.</summary>
public readonly record struct Cell(int X, int Y)
{
    /// <summary>The cell that lies so many columns and rows further on.</summary>
    public static Cell operator +(Cell cell, Cell way) => new(cell.X + way.X, cell.Y + way.Y);

    /// <summary>The way from one cell to another.</summary>
    public static Cell operator -(Cell to, Cell from) => new(to.X - from.X, to.Y - from.Y);
}
