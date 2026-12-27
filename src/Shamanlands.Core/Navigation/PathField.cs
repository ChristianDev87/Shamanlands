using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Navigation;

/// <summary>The walking time from each cell to a goal.</summary>
internal sealed class PathField
{
    /// <summary>Cost of cells from which the goal cannot be reached or that were not visited.</summary>
    public const int Unreachable = int.MaxValue;

    private readonly Grid _grid;
    private readonly int[] _costs;

    /// <summary>Initializes the field with the cost of each cell.</summary>
    public PathField(Grid grid, int[] costs)
    {
        _grid = grid;
        _costs = costs;
    }

    /// <summary>Returns the cost from a cell to the goal. A straight step on flat terrain costs 10.</summary>
    public int GetCost(Cell cell)
    {
        return _costs[_grid.GetIndex(cell)];
    }
}
