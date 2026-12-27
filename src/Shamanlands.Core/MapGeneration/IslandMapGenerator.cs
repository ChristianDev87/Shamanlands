using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Generates <see cref="MapType.Islands"/> maps.</summary>
internal sealed class IslandMapGenerator
{
    private const int One = 1024;
    private const int SeaFloorHeight = -700;
    private const int IslandHeight = 2100;
    private const int MaxCoastOffset = 500;

    private const int MaxMainIslandRadius = 48;
    private const int MinWaterWidth = 9;
    private const int MaxFlatRadius = 26;
    private const int FlatStrength = 8;

    private const int CellsPerSmallIslandAttempt = 512;
    private const int MinSmallIslandRadius = 4;
    private const int SmallIslandRadiusRange = 6;

    // Straight beach for the boat house
    private const int BeachHeight = 24;
    private const int BeachHalfWidth = 6;
    private const int BeachLength = 12;
    private const int MinBeachRise = 40;
    private const int MaxBeachRise = 260;
    private const int ShallowWaterLength = 7;
    private const int ShallowWaterHeight = -300;
    private const int MinShoreDistance = 4;

    private static readonly Cell[] Directions =
    {
        new Cell(1, 0), new Cell(0, 1), new Cell(-1, 0), new Cell(0, -1),
    };

    private readonly HeightmapBuilder _heightmap;
    private readonly DeterministicRandom _random;
    private readonly StartPositionPlanner _startPositionPlanner;
    private readonly int _size;

    /// <summary>Initializes the generator. It edits <paramref name="heightmap"/>.</summary>
    public IslandMapGenerator(HeightmapBuilder heightmap, DeterministicRandom random)
    {
        _heightmap = heightmap;
        _random = random;
        _size = heightmap.Grid.Size;
        _startPositionPlanner = new StartPositionPlanner(_size, random);
    }

    /// <summary>Generates the map and returns the start positions.</summary>
    public IReadOnlyList<Cell> Generate(int tribeCount)
    {
        StartPositions starts = _startPositionPlanner.PlaceOnGrid(tribeCount);
        int[] coast = new FractalNoise(_size / 32, amplitude: 1100, persistencePercent: 60).Generate(_size, _random);
        int[] hills = new FractalNoise(_size / 32, amplitude: 1500, persistencePercent: 50).Generate(_size, _random);
        int radius = Math.Min(starts.Clearance - MinWaterWidth, MaxMainIslandRadius);
        List<Island> islands = PlaceIslands(starts.Cells, radius);

        SetSeaFloor(coast);
        foreach (Island island in islands)
        {
            RaiseIsland(island, coast, hills);
        }

        FlattenBrush startBrush = new FlattenBrush(Math.Min(radius * 3 / 4, MaxFlatRadius), FlatStrength);
        foreach (Cell start in starts.Cells)
        {
            _heightmap.Flatten(start, startBrush);
        }

        foreach (Cell start in starts.Cells)
        {
            CreateBeach(start, starts.Clearance);
        }

        return starts.Cells;
    }

    private List<Island> PlaceIslands(IReadOnlyList<Cell> starts, int mainIslandRadius)
    {
        List<Island> islands = new List<Island>();
        foreach (Cell start in starts)
        {
            islands.Add(new Island(start, mainIslandRadius));
        }

        for (int i = 0; i < _size * _size / CellsPerSmallIslandAttempt; i++)
        {
            int x = _random.Next(_size);
            int y = _random.Next(_size);
            Island island = new Island(new Cell(x, y), MinSmallIslandRadius + _random.Next(SmallIslandRadiusRange));
            if (HasEnoughSpace(island, islands))
            {
                islands.Add(island);
            }
        }

        return islands;
    }

    private void SetSeaFloor(int[] coast)
    {
        int[] heights = new int[coast.Length];
        for (int i = 0; i < heights.Length; i++)
        {
            heights[i] = SeaFloorHeight + coast[i] / 4;
        }

        _heightmap.SetHeights(heights);
    }

    private bool HasEnoughSpace(Island island, List<Island> otherIslands)
    {
        foreach (Island other in otherIslands)
        {
            if (AreTooClose(island, other))
            {
                return false;
            }
        }

        return true;
    }

    private bool AreTooClose(Island first, Island second)
    {
        long x = GetWrappedDistance(first.Center.X, second.Center.X);
        long y = GetWrappedDistance(first.Center.Y, second.Center.Y);
        return IntMath.Sqrt(x * x + y * y) <= (first.Radius + second.Radius) * 5 / 4 + 2;
    }

    private int GetWrappedDistance(int from, int to)
    {
        int distance = (to - from + _size) % _size;
        return Math.Min(distance, _size - distance);
    }

    private void RaiseIsland(Island island, int[] coast, int[] hills)
    {
        // The coast noise can extend the island beyond its radius
        int reach = island.Radius * 5 / 4;
        for (int y = -reach; y <= reach; y++)
        {
            for (int x = -reach; x <= reach; x++)
            {
                Cell corner = island.Center + new Cell(x, y);
                int index = _heightmap.Grid.GetIndex(corner);
                int offset = Math.Clamp(coast[index] * 2 / 5, -MaxCoastOffset, MaxCoastOffset);
                int distance = (x * x + y * y) * One / (island.Radius * island.Radius) + offset;
                int weight = Math.Min((One - distance) * 3, One);
                if (weight > 0)
                {
                    int height = SeaFloorHeight + weight * (IslandHeight + hills[index] / 2) / One;
                    _heightmap[corner] = Math.Max(_heightmap[corner], height);
                }
            }
        }
    }

    private void CreateBeach(Cell start, int clearance)
    {
        Cell direction = Directions[_random.Next(Directions.Length)];
        int shore = MinShoreDistance;
        while (shore < clearance && _heightmap[GetBeachCorner(start, direction, shore, 0)] > 0)
        {
            shore++;
        }

        if (shore >= clearance)
        {
            return;
        }

        for (int side = -BeachHalfWidth; side <= BeachHalfWidth; side++)
        {
            for (int i = 0; i < BeachLength; i++)
            {
                Cell corner = GetBeachCorner(start, direction, shore - i, side);
                int min = BeachHeight + i * MinBeachRise;
                int max = BeachHeight + i * MaxBeachRise;
                _heightmap[corner] = Math.Clamp(_heightmap[corner], min, max);
            }

            for (int i = 1; i <= ShallowWaterLength; i++)
            {
                Cell corner = GetBeachCorner(start, direction, shore + i, side);
                _heightmap[corner] = Math.Min(_heightmap[corner], ShallowWaterHeight);
            }
        }
    }

    private static Cell GetBeachCorner(Cell start, Cell direction, int distance, int side)
    {
        int x = direction.X * distance + direction.Y * side;
        int y = direction.Y * distance + direction.X * side;
        return start + new Cell(x, y);
    }

    private sealed class Island
    {
        public Island(Cell center, int radius)
        {
            Center = center;
            Radius = radius;
        }

        public Cell Center { get; }

        public int Radius { get; }
    }
}
