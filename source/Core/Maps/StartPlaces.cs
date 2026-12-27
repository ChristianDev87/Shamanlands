namespace Shamanlands.Core;

/// <summary>Where the tribes begin.</summary>
/// <param name="Cells">One for every tribe.</param>
/// <param name="Room">Half the way to the nearest neighbour, so much room everyone has.</param>
internal sealed record StartPlaces(IReadOnlyList<Cell> Cells, int Room)
{
    // Distance of the starts from the middle, percent of the map size
    private const int DistancePercent = 34;

    // Sixteen points on a circle
    private const int CircleRadius = 1024;

    private static readonly Cell[] Directions =
    [
        new(1024, 0), new(946, 392), new(724, 724), new(392, 946),
        new(0, 1024), new(-392, 946), new(-724, 724), new(-946, 392),
        new(-1024, 0), new(-946, -392), new(-724, -724), new(-392, -946),
        new(0, -1024), new(392, -946), new(724, -724), new(946, -392),
    ];

    /// <summary>Evenly on a circle around the middle, turned differently on every map.</summary>
    public static IReadOnlyList<Cell> OnCircle(int mapSize, int tribes, RandomSequence random)
    {
        int radius = mapSize * DistancePercent / 100;
        int middle = mapSize / 2;
        int first = random.Below(Directions.Length);
        var starts = new List<Cell>();
        for (int i = 0; i < tribes; i++)
        {
            Cell direction = Directions[(first + i * Directions.Length / tribes) % Directions.Length];
            starts.Add(new Cell(
                middle + direction.X * radius / CircleRadius,
                middle + direction.Y * radius / CircleRadius));
        }

        return starts;
    }

    /// <summary>In rows and columns, so that everyone gets an island of the same size.</summary>
    public static StartPlaces InRows(int mapSize, int tribes, RandomSequence random)
    {
        int columns = tribes switch
        {
            <= 2 => tribes,
            <= 4 => 2,
            <= 6 => 3,
            _ => 4,
        };
        int rows = (tribes + columns - 1) / columns;
        int width = mapSize / columns;
        int depth = mapSize / rows;
        // One after the other, their order decides about the map
        int offsetX = random.Below(mapSize);
        int offsetY = random.Below(mapSize);
        bool isTurned = random.Below(2) == 1;

        var starts = new List<Cell>();
        for (int i = 0; i < tribes; i++)
        {
            int across = (i % columns * width + offsetX) % mapSize;
            int down = (i / columns * depth + offsetY) % mapSize;
            starts.Add(isTurned ? new Cell(down, across) : new Cell(across, down));
        }

        int nearest = Math.Min(Math.Min(width, depth), mapSize / 2);
        return new StartPlaces(starts, nearest / 2);
    }
}
