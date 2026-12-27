namespace Shamanlands.Core;

/// <summary>Shapes a sea with one large island per tribe and small ones in between for outposts.</summary>
internal sealed class IslandMaker(Relief relief, RandomSequence random)
{
    private const int One = 1024;
    private const int SeaFloor = -700;

    // Large islands keep this distance to the middle between two starts, and do not grow beyond the largest radius
    private const int WaterBetween = 9;
    private const int LargestRadius = 48;
    private const int LargestLevelRadius = 26;
    private const int LevelPull = 8;

    // Small islands: so many cells for each attempt to place one
    private const int CellsPerAttempt = 512;
    private const int SmallestRadius = 4;
    private const int RadiusChoices = 6;

    private const int IslandHeight = 2100;
    private const int LargestSurf = 500;

    // A straight strip of shore where a boat house fits
    private const int BeachHeight = 24;
    private const int BeachHalfWidth = 6;
    private const int BeachDepth = 12;
    private const int BeachLeastRise = 40;
    private const int BeachLargestRise = 260;
    private const int BeachWaterWidth = 7;
    private const int BeachWaterDepth = -300;
    private const int FirstPossibleShore = 4;

    private static readonly Cell[] Sides = [new(1, 0), new(0, 1), new(-1, 0), new(0, -1)];

    private readonly int _size = relief.Grid.Size;

    /// <summary>Shapes the whole map and returns where the tribes start.</summary>
    public IReadOnlyList<Cell> Shape(int tribes)
    {
        var starts = StartPlaces.InRows(_size, tribes, random);
        int[] surf = new Waves(Count: _size / 32, Height: 1100, KeptPercent: 60).Create(_size, random);
        int[] hills = new Waves(Count: _size / 32, Height: 1500, KeptPercent: 50).Create(_size, random);
        int radius = Math.Min(starts.Room - WaterBetween, LargestRadius);
        List<Island> islands = Scatter(starts.Cells, radius);

        relief.Replace([.. surf.Select(height => SeaFloor + height / 4)]);
        foreach (Island island in islands)
        {
            Raise(island, surf, hills);
        }

        foreach (Cell start in starts.Cells)
        {
            relief.Level(start, new Levelling(Math.Min(radius * 3 / 4, LargestLevelRadius), LevelPull));
        }

        foreach (Cell start in starts.Cells)
        {
            FlattenBeach(start, starts.Room);
        }

        return starts.Cells;
    }

    private List<Island> Scatter(IReadOnlyList<Cell> starts, int largeRadius)
    {
        List<Island> islands = [.. starts.Select(start => new Island(start, largeRadius))];
        for (int i = 0; i < _size * _size / CellsPerAttempt; i++)
        {
            // One after the other, their order decides about the map
            int x = random.Below(_size);
            int y = random.Below(_size);
            var island = new Island(new Cell(x, y), SmallestRadius + random.Below(RadiusChoices));
            if (islands.All(other => IsApart(island, other)))
            {
                islands.Add(island);
            }
        }

        return islands;
    }

    private bool IsApart(Island island, Island other)
    {
        long x = DistanceAround(other.Middle.X, island.Middle.X);
        long y = DistanceAround(other.Middle.Y, island.Middle.Y);
        return WholeNumbers.SquareRoot(x * x + y * y) > (other.Radius + island.Radius) * 5 / 4 + 2;
    }

    private int DistanceAround(int from, int to)
    {
        int way = (from - to + _size) % _size;
        return Math.Min(way, _size - way);
    }

    private void Raise(Island island, int[] surf, int[] hills)
    {
        int reach = island.Radius * 5 / 4;
        for (int y = -reach; y <= reach; y++)
        {
            for (int x = -reach; x <= reach; x++)
            {
                Cell corner = island.Middle + new Cell(x, y);
                int i = relief.Grid.Index(corner);
                // The surf moves the shore in and out, otherwise every island would be a circle
                int shift = Math.Clamp(surf[i] * 2 / 5, -LargestSurf, LargestSurf);
                int distance = (x * x + y * y) * One / (island.Radius * island.Radius) + shift;
                int strength = Math.Min((One - distance) * 3, One);
                // Beyond its shore an island leaves the sea floor as it is
                if (strength > 0)
                {
                    int height = SeaFloor + strength * (IslandHeight + hills[i] / 2) / One;
                    relief[corner] = Math.Max(relief[corner], height);
                }
            }
        }
    }

    private void FlattenBeach(Cell start, int room)
    {
        Cell side = Sides[random.Below(Sides.Length)];
        Cell CornerAt(int distance, int across) =>
            start + new Cell(side.X * distance + side.Y * across, side.Y * distance + side.X * across);

        int shore = FirstPossibleShore;
        while (shore < room && relief[CornerAt(shore, 0)] > 0)
        {
            shore++;
        }

        if (shore >= room)
        {
            return;
        }

        for (int across = -BeachHalfWidth; across <= BeachHalfWidth; across++)
        {
            for (int depth = 0; depth < BeachDepth; depth++)
            {
                Cell corner = CornerAt(shore - depth, across);
                int lowest = BeachHeight + depth * BeachLeastRise;
                int highest = BeachHeight + depth * BeachLargestRise;
                relief[corner] = Math.Clamp(relief[corner], lowest, highest);
            }

            for (int distance = 1; distance <= BeachWaterWidth; distance++)
            {
                Cell corner = CornerAt(shore + distance, across);
                relief[corner] = Math.Min(relief[corner], BeachWaterDepth);
            }
        }
    }

    // Round before the surf gives it its shape
    private readonly record struct Island(Cell Middle, int Radius);
}
