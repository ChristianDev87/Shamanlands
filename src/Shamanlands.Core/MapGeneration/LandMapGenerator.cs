using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Generates maps on which all tribes are connected by land. All methods return the start positions.</summary>
internal sealed class LandMapGenerator
{
    private const int One = 1024;

    private const int MountainBaseHeight = 900;
    private const int RidgeHeight = 1700;

    private const int SeaFloorHeight = -800;
    private const int SeaRadiusPercent = 22;

    // Space for the path between the sea and the line from one start position to the next
    private const int ShoreWidth = 6;

    // Fixed-point scale of the distance to the map center
    private const int DistanceScale = 64;
    private const int ShoreSlopeLength = 8 * DistanceScale;

    private static readonly FlattenBrush StartBrush = new FlattenBrush(radius: 26, strength: 8);
    private static readonly FlattenBrush PathBrush = new FlattenBrush(radius: 8, strength: 3);
    private static readonly FlattenBrush MountainPathBrush = new FlattenBrush(radius: 9, strength: 4);
    private static readonly FlattenBrush ShorePathBrush = new FlattenBrush(radius: 8, strength: 4);

    private readonly HeightmapBuilder _heightmap;
    private readonly DeterministicRandom _random;
    private readonly StartPositionPlanner _startPositionPlanner;
    private readonly int _size;
    private readonly Cell _center;

    /// <summary>Initializes the generator. It edits <paramref name="heightmap"/>.</summary>
    public LandMapGenerator(HeightmapBuilder heightmap, DeterministicRandom random)
    {
        _heightmap = heightmap;
        _random = random;
        _size = heightmap.Grid.Size;
        _center = new Cell(_size / 2, _size / 2);
        _startPositionPlanner = new StartPositionPlanner(_size, random);
    }

    /// <summary>Generates a <see cref="MapType.Hills"/> map.</summary>
    public IReadOnlyList<Cell> GenerateHills(int tribeCount)
    {
        return GenerateRollingLand(tribeCount, new FractalNoise(_size / 32, amplitude: 3600, persistencePercent: 45), 1500);
    }

    /// <summary>Generates a <see cref="MapType.Lakes"/> map.</summary>
    public IReadOnlyList<Cell> GenerateLakes(int tribeCount)
    {
        return GenerateRollingLand(tribeCount, new FractalNoise(_size / 16, amplitude: 3000, persistencePercent: 45), 750);
    }

    /// <summary>Generates a <see cref="MapType.Mountains"/> map.</summary>
    public IReadOnlyList<Cell> GenerateMountains(int tribeCount)
    {
        IReadOnlyList<Cell> starts = _startPositionPlanner.PlaceOnCircle(tribeCount).Cells;
        int[] ridges = new FractalNoise(_size / 32, amplitude: 3000, persistencePercent: 50).Generate(_size, _random);
        int[] heights = new FractalNoise(_size / 64, amplitude: 1500, persistencePercent: 50).Generate(_size, _random);
        for (int i = 0; i < heights.Length; i++)
        {
            // Ridged noise: the zero crossings become ridges
            int ridge = Math.Max(RidgeHeight - Math.Abs(ridges[i]) * 2, 0);
            heights[i] += MountainBaseHeight + ridge * 17 / 10;
        }

        _heightmap.SetHeights(heights);
        ConnectToCenter(starts, MountainPathBrush);
        FlattenStarts(starts);
        return starts;
    }

    /// <summary>Generates an <see cref="MapType.InlandSea"/> map.</summary>
    public IReadOnlyList<Cell> GenerateInlandSea(int tribeCount)
    {
        IReadOnlyList<Cell> starts = _startPositionPlanner.PlaceOnCircle(tribeCount).Cells;
        GenerateNoiseTerrain(new FractalNoise(_size / 32, amplitude: 2600, persistencePercent: 45), 1700);
        FloodCenter(GetSeaRadius(starts));
        ConnectAroundSea(starts);
        FlattenStarts(starts);
        return starts;
    }

    private IReadOnlyList<Cell> GenerateRollingLand(int tribeCount, FractalNoise noise, int baseHeight)
    {
        IReadOnlyList<Cell> starts = _startPositionPlanner.PlaceOnCircle(tribeCount).Cells;
        GenerateNoiseTerrain(noise, baseHeight);
        ConnectToCenter(starts, PathBrush);
        FlattenStarts(starts);
        return starts;
    }

    private void GenerateNoiseTerrain(FractalNoise noise, int baseHeight)
    {
        int[] heights = noise.Generate(_size, _random);
        for (int i = 0; i < heights.Length; i++)
        {
            heights[i] += baseHeight;
        }

        _heightmap.SetHeights(heights);
    }

    private void ConnectToCenter(IReadOnlyList<Cell> starts, FlattenBrush brush)
    {
        foreach (Cell start in starts)
        {
            _heightmap.CarvePath(start, _center, brush, _random);
        }
    }

    private void FlattenStarts(IReadOnlyList<Cell> starts)
    {
        foreach (Cell start in starts)
        {
            _heightmap.Flatten(start, StartBrush);
        }
    }

    private int GetSeaRadius(IReadOnlyList<Cell> starts)
    {
        // The paths between neighboring start positions must not be flooded. Two tribes are connected across the edge
        int limit = _size / 4;
        if (starts.Count > 2)
        {
            limit = _size;
            for (int i = 0; i < starts.Count; i++)
            {
                Cell next = starts[(i + 1) % starts.Count];
                Cell midpoint = new Cell((starts[i].X + next.X) / 2, (starts[i].Y + next.Y) / 2);
                limit = Math.Min(limit, GetLength(midpoint - _center));
            }
        }

        return Math.Min(_size * SeaRadiusPercent / 100, limit - ShoreWidth);
    }

    private void FloodCenter(int radius)
    {
        int[] noise = new FractalNoise(_size / 32, amplitude: 1100, persistencePercent: 60).Generate(_size, _random);
        for (int y = 0; y < _size; y++)
        {
            for (int x = 0; x < _size; x++)
            {
                Cell corner = new Cell(x, y);
                int offset = noise[_heightmap.Grid.GetIndex(corner)] * _size / 256 * 2 / 3;
                int distance = GetLength(corner - _center) * DistanceScale + offset;
                int weight = Math.Clamp((radius * DistanceScale - distance) * One / ShoreSlopeLength, 0, One);
                _heightmap[corner] += (SeaFloorHeight - _heightmap[corner]) * weight / One;
            }
        }
    }

    private void ConnectAroundSea(IReadOnlyList<Cell> starts)
    {
        if (starts.Count == 2)
        {
            // Two tribes face each other across the sea, so the path uses the wrapping of the map
            Cell outward = starts[0] - _center;
            Cell end = starts[1] + new Cell(GetWrapOffset(outward.X), GetWrapOffset(outward.Y));
            _heightmap.CarvePath(starts[0], end, ShorePathBrush, _random);
            return;
        }

        for (int i = 0; i < starts.Count; i++)
        {
            _heightmap.CarvePath(starts[i], starts[(i + 1) % starts.Count], ShorePathBrush, _random);
        }
    }

    private int GetWrapOffset(int offset)
    {
        if (Math.Abs(offset) <= _size / 8)
        {
            return 0;
        }

        return Math.Sign(offset) * _size;
    }

    private static int GetLength(Cell vector)
    {
        return (int)IntMath.Sqrt(vector.X * vector.X + vector.Y * vector.Y);
    }
}
