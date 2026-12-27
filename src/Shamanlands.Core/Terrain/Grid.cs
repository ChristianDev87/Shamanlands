using System.Numerics;

namespace Shamanlands.Core.Terrain;

/// <summary>Square grid that wraps around at its edges.</summary>
public sealed class Grid
{
    /// <summary>Initializes a grid with <paramref name="size"/> cells per side, which must be a power of two.</summary>
    public Grid(int size)
    {
        if (!BitOperations.IsPow2(size))
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, "The size must be a power of two.");
        }

        Size = size;
    }

    /// <summary>Gets the number of cells per side.</summary>
    public int Size { get; }

    /// <summary>Gets the total number of cells.</summary>
    public int CellCount
    {
        get
        {
            return Size * Size;
        }
    }

    /// <summary>Returns the row-major index of a cell. Coordinates outside the grid wrap around.</summary>
    public int GetIndex(Cell cell)
    {
        return Wrap(cell.Y) * Size + Wrap(cell.X);
    }

    /// <summary>Returns the distance between two cells in steps, including diagonal steps and wrapping.</summary>
    public int GetDistance(Cell from, Cell to)
    {
        return Math.Max(GetDistance(from.X, to.X), GetDistance(from.Y, to.Y));
    }

    private int Wrap(int coordinate)
    {
        return coordinate & (Size - 1);
    }

    private int GetDistance(int from, int to)
    {
        return Math.Abs(Wrap(to - from + Size / 2) - Size / 2);
    }
}
