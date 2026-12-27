using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Distributes the start positions of the tribes on a map.</summary>
internal sealed class StartPositionPlanner
{
    private const int CircleRadiusPercent = 34;

    // Unit circle in 16 steps, scaled by DirectionLength
    private const int DirectionLength = 1024;

    private static readonly Cell[] Directions =
    {
        new Cell(1024, 0), new Cell(946, 392), new Cell(724, 724), new Cell(392, 946), new Cell(0, 1024),
        new Cell(-392, 946), new Cell(-724, 724), new Cell(-946, 392), new Cell(-1024, 0),
        new Cell(-946, -392), new Cell(-724, -724), new Cell(-392, -946), new Cell(0, -1024),
        new Cell(392, -946), new Cell(724, -724), new Cell(946, -392),
    };

    private readonly int _mapSize;
    private readonly DeterministicRandom _random;

    /// <summary>Initializes the planner for a map.</summary>
    public StartPositionPlanner(int mapSize, DeterministicRandom random)
    {
        _mapSize = mapSize;
        _random = random;
    }

    /// <summary>Places the tribes evenly on a randomly rotated circle around the map center.</summary>
    public StartPositions PlaceOnCircle(int tribeCount)
    {
        int radius = _mapSize * CircleRadiusPercent / 100;
        int center = _mapSize / 2;
        int rotation = _random.Next(Directions.Length);
        List<Cell> cells = new List<Cell>();
        for (int i = 0; i < tribeCount; i++)
        {
            Cell direction = Directions[(rotation + i * Directions.Length / tribeCount) % Directions.Length];
            int x = center + direction.X * radius / DirectionLength;
            int y = center + direction.Y * radius / DirectionLength;
            cells.Add(new Cell(x, y));
        }

        // Half the length of the arc between two neighbors, with pi rounded to 3
        int clearance = Math.Min(radius, 3 * radius / tribeCount);
        return new StartPositions(cells, clearance);
    }

    /// <summary>Places the tribes on a randomly shifted grid, so that all of them have the same space.</summary>
    public StartPositions PlaceOnGrid(int tribeCount)
    {
        int columns = GetColumnCount(tribeCount);
        int rows = (tribeCount + columns - 1) / columns;
        int columnWidth = _mapSize / columns;
        int rowHeight = _mapSize / rows;
        int offsetX = _random.Next(_mapSize);
        int offsetY = _random.Next(_mapSize);
        bool isTransposed = _random.Next(2) == 1;

        List<Cell> cells = new List<Cell>();
        for (int i = 0; i < tribeCount; i++)
        {
            int x = (i % columns * columnWidth + offsetX) % _mapSize;
            int y = (i / columns * rowHeight + offsetY) % _mapSize;
            if (isTransposed)
            {
                cells.Add(new Cell(y, x));
            }
            else
            {
                cells.Add(new Cell(x, y));
            }
        }

        int spacing = Math.Min(Math.Min(columnWidth, rowHeight), _mapSize / 2);
        return new StartPositions(cells, spacing / 2);
    }

    private static int GetColumnCount(int tribeCount)
    {
        if (tribeCount <= 2)
        {
            return tribeCount;
        }

        if (tribeCount <= 4)
        {
            return 2;
        }

        if (tribeCount <= 6)
        {
            return 3;
        }

        return 4;
    }
}
