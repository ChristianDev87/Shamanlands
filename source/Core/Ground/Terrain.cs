namespace Shamanlands.Core;

/// <summary>The ground: one height per corner of the cells. Zero or less is water.</summary>
public sealed class Terrain
{
    /// <summary>
    /// Units per cell. Heights use the same measure, so 1024 is as high as a cell is wide.
    /// </summary>
    public const int CellSize = 1024;

    // Largest difference within a cell that can be walked on: P3CONST_WALK_ALT_DIFF2 of the original, four units here
    // are one of theirs. Checked cell by cell on two whole maps
    private const int WalkableSpan = 384 * 4;

    private readonly int[] _heights;

    /// <summary><paramref name="heights"/> holds the corners row by row.</summary>
    public Terrain(Grid grid, int[] heights)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(heights.Length, grid.CellCount);
        Grid = grid;
        _heights = heights;
    }

    /// <summary>Size of the map and how it wraps around.</summary>
    public Grid Grid { get; }

    /// <summary>All corners, row by row.</summary>
    public ReadOnlySpan<int> Heights => _heights;

    /// <summary>Height of the upper left corner of a cell.</summary>
    public int Height(Cell corner) => _heights[Grid.Index(corner)];

    /// <summary>
    /// Highest minus lowest corner of a cell. What lies under water counts as water level.
    /// </summary>
    public int HeightSpan(Cell cell)
    {
        int first = Math.Max(Height(cell), 0);
        int right = Math.Max(Height(cell + new Cell(1, 0)), 0);
        int below = Math.Max(Height(cell + new Cell(0, 1)), 0);
        int opposite = Math.Max(Height(cell + new Cell(1, 1)), 0);
        int highest = Math.Max(Math.Max(first, right), Math.Max(below, opposite));
        int lowest = Math.Min(Math.Min(first, right), Math.Min(below, opposite));
        return highest - lowest;
    }

    /// <summary>True when at least one corner is above water, that is enough to walk.</summary>
    public bool IsDry(Cell cell) =>
        Height(cell) > 0 || Height(cell + new Cell(1, 0)) > 0 ||
        Height(cell + new Cell(0, 1)) > 0 || Height(cell + new Cell(1, 1)) > 0;

    /// <summary>True where nobody can walk because of the slope.</summary>
    public bool IsTooSteep(Cell cell) => HeightSpan(cell) > WalkableSpan;

    /// <summary>True when somebody can stay standing there.</summary>
    public bool HasFooting(Cell cell) => IsDry(cell) && !IsTooSteep(cell);

    /// <summary>
    /// True when one can walk from a cell to the one next to it. A cell that is too steep can only be left downwards.
    /// </summary>
    public bool CanStep(Cell from, Cell to)
    {
        if (from == to || HasFooting(to))
        {
            return true;
        }

        return Height(to) > 0 && IsTooSteep(from) && Height(to) < Height(from);
    }
}
