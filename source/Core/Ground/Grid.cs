using System.Numerics;

namespace Shamanlands.Core;

/// <summary>
/// A square of cells that wraps around at its edges: whoever leaves on the right comes back on the left.
/// </summary>
public sealed class Grid
{
    /// <summary><paramref name="size"/> is the number of cells per side, a power of two.</summary>
    public Grid(int size)
    {
        if (!BitOperations.IsPow2(size))
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, "A map needs a power of two as its size");
        }

        Size = size;
    }

    /// <summary>Cells per side.</summary>
    public int Size { get; }

    /// <summary>Number of all cells.</summary>
    public int CellCount => Size * Size;

    /// <summary>Place of a cell in a list that holds the map row by row. Cells beyond the edge are fine.</summary>
    public int Index(Cell cell) => Wrapped(cell.Y) * Size + Wrapped(cell.X);

    /// <summary>
    /// Steps from one cell to the other when diagonal steps are allowed, also across the edge.
    /// </summary>
    public int CellsBetween(Cell from, Cell to) => Math.Max(Distance(from.X, to.X), Distance(from.Y, to.Y));

    // Right for negative numbers as well, because the size is a power of two
    private int Wrapped(int line) => line & (Size - 1);

    private int Distance(int from, int to) => Math.Abs(Wrapped(to - from + Size / 2) - Size / 2);
}
