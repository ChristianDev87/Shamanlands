using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Navigation;

/// <summary>Finds paths by spreading out from the goal, with the cheapest cells first (Dial's algorithm).</summary>
internal sealed class PathFinder
{
    // Each step must cost less than the number of buckets
    private const int BucketCount = 256;

    private const int StraightCost = 10;
    private const int DiagonalCost = 14;

    // Sliding down a slope is only worth it if the detour would be several cells long
    private const int SlideCost = 60;

    // The slowest speed uphill is one fifteenth of the speed on flat terrain
    private const int MinSlopeFactor = WalkableTerrain.SlopeLimit / 15;

    // Cells around the path are useful as well, because people push each other aside
    private const int ExtraCost = 64;

    private static readonly Cell[] Steps =
    {
        new Cell(-1, 0), new Cell(1, 0), new Cell(0, -1), new Cell(0, 1),
        new Cell(-1, -1), new Cell(1, -1), new Cell(-1, 1), new Cell(1, 1),
    };

    private readonly WalkableTerrain _terrain;
    private readonly Grid _grid;
    private readonly List<Cell>[] _buckets = new List<Cell>[BucketCount];
    private int _openCount;

    /// <summary>Initializes the path finder.</summary>
    public PathFinder(WalkableTerrain terrain)
    {
        _terrain = terrain;
        _grid = terrain.Heightmap.Grid;
        for (int i = 0; i < BucketCount; i++)
        {
            _buckets[i] = new List<Cell>();
        }
    }

    /// <summary>Returns the time of a step, or <see cref="PathField.Unreachable"/> if one cell has no footing.</summary>
    /// <param name="from">The cell in which the step starts.</param>
    /// <param name="step">The step to the next cell.</param>
    public int GetStepCost(Cell from, Cell step)
    {
        Cell to = from + step;
        if (!_terrain.HasFooting(from) || !_terrain.HasFooting(to))
        {
            return PathField.Unreachable;
        }

        int baseCost = StraightCost;
        if (step.X != 0 && step.Y != 0)
        {
            baseCost = DiagonalCost;
        }

        // Half of the way is in each cell
        Direction direction = Direction.FromStep(step.X, step.Y);
        int cost = (GetCellCost(from, direction, baseCost) + GetCellCost(to, direction, baseCost)) / 2;
        return Math.Clamp(cost, baseCost / 2, BucketCount - 1);
    }

    /// <summary>
    /// Finds the path between two cells. Returns <see langword="null"/> if the goal cannot be reached.
    /// </summary>
    public PathField? Find(Cell start, Cell goal)
    {
        PathField? path = Find(new Cell[] { start }, goal);
        if (path is null || path.GetCost(start) == PathField.Unreachable)
        {
            return null;
        }

        return path;
    }

    /// <summary>
    /// Finds the paths from several cells to the same goal. Returns <see langword="null"/> if the goal has no footing.
    /// The cost of a start is <see cref="PathField.Unreachable"/> if there is no path from it.
    /// </summary>
    public PathField? Find(IReadOnlyList<Cell> starts, Cell goal)
    {
        if (!_terrain.HasFooting(goal))
        {
            return null;
        }

        int[] costs = new int[_grid.CellCount];
        Array.Fill(costs, PathField.Unreachable);
        Open(costs, goal, 0);
        int reachedCount = 0;
        for (int cost = 0; _openCount > 0; cost++)
        {
            while (reachedCount < starts.Count && costs[_grid.GetIndex(starts[reachedCount])] < cost - ExtraCost)
            {
                reachedCount++;
            }

            if (reachedCount == starts.Count)
            {
                break;
            }

            Expand(costs, cost);
        }

        Clear();
        return new PathField(_grid, costs);
    }

    private void Open(int[] costs, Cell cell, int cost)
    {
        costs[_grid.GetIndex(cell)] = cost;
        _buckets[cost % BucketCount].Add(cell);
        _openCount++;
    }

    private void Clear()
    {
        foreach (List<Cell> bucket in _buckets)
        {
            bucket.Clear();
        }

        _openCount = 0;
    }

    private void Expand(int[] costs, int cost)
    {
        List<Cell> bucket = _buckets[cost % BucketCount];
        while (bucket.Count > 0)
        {
            Cell cell = bucket[^1];
            bucket.RemoveAt(bucket.Count - 1);
            _openCount--;
            if (costs[_grid.GetIndex(cell)] != cost)
            {
                // A cheaper way was found in the meantime
                continue;
            }

            foreach (Cell step in Steps)
            {
                // The search runs backwards, so people walk from the neighbor to this cell
                Cell neighbor = cell - step;
                int neighborCost = costs[_grid.GetIndex(neighbor)];
                if (neighborCost <= cost)
                {
                    continue;
                }

                int stepCost = GetSearchCost(neighbor, step);
                if (stepCost != PathField.Unreachable && cost + stepCost < neighborCost)
                {
                    Open(costs, neighbor, cost + stepCost);
                }
            }
        }
    }

    private int GetSearchCost(Cell from, Cell step)
    {
        Cell slideStep = _terrain.GetSlideStep(from);
        if (slideStep != new Cell(0, 0))
        {
            if (slideStep == step && _terrain.IsFree(from))
            {
                return SlideCost;
            }

            return PathField.Unreachable;
        }

        if (step.X != 0 && step.Y != 0 && !_terrain.CanStepDiagonally(from, step))
        {
            return PathField.Unreachable;
        }

        return GetStepCost(from, step);
    }

    private int GetCellCost(Cell cell, Direction direction, int baseCost)
    {
        int factor = WalkableTerrain.SlopeLimit - _terrain.GetSlope(cell, direction.X, direction.Y);
        return baseCost * WalkableTerrain.SlopeLimit / Math.Max(factor, MinSlopeFactor);
    }
}
