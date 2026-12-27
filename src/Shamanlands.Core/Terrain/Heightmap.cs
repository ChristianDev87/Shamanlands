namespace Shamanlands.Core.Terrain;

/// <summary>Terrain heights at the cell corners. Heights of zero or less are below sea level.</summary>
public sealed class Heightmap
{
    /// <summary>Length units per cell. Heights use the same unit.</summary>
    public const int UnitsPerCell = 1024;

    // P3CONST_WALK_ALT_DIFF2 of the original (384), converted to our units
    private const int MaxWalkableHeightRange = 384 * 4;

    private readonly int[] _heights;

    /// <summary>Initializes the heightmap from row-major heights.</summary>
    public Heightmap(Grid grid, int[] heights)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(heights.Length, grid.CellCount);
        Grid = grid;
        _heights = heights;
    }

    /// <summary>Gets the grid that defines size and wrapping.</summary>
    public Grid Grid { get; }

    /// <summary>Gets a number that changes whenever a height changes.</summary>
    public int Version { get; private set; }

    /// <summary>Gets all heights in row-major order.</summary>
    public ReadOnlySpan<int> Heights
    {
        get
        {
            return _heights;
        }
    }

    /// <summary>Returns the height of the upper left corner of a cell.</summary>
    public int GetHeight(Cell corner)
    {
        return _heights[Grid.GetIndex(corner)];
    }

    /// <summary>Changes the height of the upper left corner of a cell.</summary>
    internal void SetHeight(Cell corner, int height)
    {
        _heights[Grid.GetIndex(corner)] = height;
        Version++;
    }

    /// <summary>
    /// Returns the difference between the highest and lowest corner of a cell. Corners below sea level count as zero.
    /// </summary>
    public int GetHeightRange(Cell cell)
    {
        int topLeft = Math.Max(GetHeight(cell), 0);
        int topRight = Math.Max(GetHeight(cell + new Cell(1, 0)), 0);
        int bottomLeft = Math.Max(GetHeight(cell + new Cell(0, 1)), 0);
        int bottomRight = Math.Max(GetHeight(cell + new Cell(1, 1)), 0);
        int max = Math.Max(Math.Max(topLeft, topRight), Math.Max(bottomLeft, bottomRight));
        int min = Math.Min(Math.Min(topLeft, topRight), Math.Min(bottomLeft, bottomRight));
        return max - min;
    }

    /// <summary>Returns whether at least one corner of the cell is above sea level.</summary>
    public bool IsLand(Cell cell)
    {
        return GetHeight(cell) > 0 || GetHeight(cell + new Cell(1, 0)) > 0 ||
        GetHeight(cell + new Cell(0, 1)) > 0 || GetHeight(cell + new Cell(1, 1)) > 0;
    }

    /// <summary>Returns whether the cell is too steep to walk on.</summary>
    public bool IsSteep(Cell cell)
    {
        return GetHeightRange(cell) > MaxWalkableHeightRange;
    }

    /// <summary>Returns whether a unit can stand on the cell.</summary>
    public bool IsWalkable(Cell cell)
    {
        return IsLand(cell) && !IsSteep(cell);
    }

    /// <summary>
    /// Returns whether a unit can walk between two adjacent cells. Steep cells can only be left downhill.
    /// </summary>
    public bool CanWalk(Cell from, Cell to)
    {
        if (from == to || IsWalkable(to))
        {
            return true;
        }

        return GetHeight(to) > 0 && IsSteep(from) && GetHeight(to) < GetHeight(from);
    }
}
