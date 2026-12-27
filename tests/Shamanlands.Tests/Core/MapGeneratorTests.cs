using Shamanlands.Core.Common;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Terrain;
using Shamanlands.Tests.Recordings;

namespace Shamanlands.Tests.Core;

public sealed class MapGeneratorTests
{
    private const int MinStartDistance = 30;

    private static readonly (int Size, int TribeCount)[] RecordedLayouts =
    {
        (128, 2), (128, 4), (256, 2), (256, 3), (256, 4), (256, 6), (256, 8), (512, 2), (512, 8),
    };

    private static readonly (int Size, int TribeCount)[] CheckedLayouts =
    {
        (128, 2), (128, 4), (256, 3), (256, 8), (512, 8),
    };

    public static TheoryData<MapType> MapTypes
    {
        get
        {
            return new TheoryData<MapType>(Enum.GetValues<MapType>());
        }
    }

    [Theory]
    [MemberData(nameof(MapTypes))]
    public void Generate_RecordedSettings_MatchesRecording(MapType type)
    {
        Recording recording = RecordingLoader.Load("random_maps.txt");
        foreach ((int size, int tribeCount) in RecordedLayouts)
        {
            string scene = $"kind{(int)type + 1}_size{size}_tribes{tribeCount}";
            for (int seed = 1; seed <= 8; seed++)
            {
                GameMap map = MapGenerator.Generate(new MapGeneratorSettings(size, tribeCount, (ulong)seed, type));

                Assert.Equal(recording.GetValue(scene, seed, "heights"), ComputeHeightChecksum(map));
                Assert.Equal(recording.GetValue(scene, seed, "starts"), ComputeStartChecksum(map));
            }
        }
    }

    [Theory]
    [MemberData(nameof(MapTypes))]
    public void Generate_AnySettings_ConnectsStartsExceptOnIslands(MapType type)
    {
        foreach (GameMap map in GenerateCheckedMaps(type))
        {
            bool[] isReachable = FindReachableCells(map.Heightmap, map.StartPositions[0].Cell);
            foreach (StartPosition start in map.StartPositions.Skip(1))
            {
                Assert.Equal(type != MapType.Islands, isReachable[map.Heightmap.Grid.GetIndex(start.Cell)]);
            }
        }
    }

    [Theory]
    [MemberData(nameof(MapTypes))]
    public void Generate_AnySettings_KeepsMinimumStartDistance(MapType type)
    {
        foreach (GameMap map in GenerateCheckedMaps(type))
        {
            for (int i = 1; i < map.StartPositions.Count; i++)
            {
                int distance = map.Heightmap.Grid.GetDistance(
                    map.StartPositions[i - 1].Cell, map.StartPositions[i].Cell);
                Assert.True(distance >= MinStartDistance, $"Distance is {distance}");
            }
        }
    }

    [Fact]
    public void PickType_ManySeeds_ReturnsAllTypes()
    {
        HashSet<MapType> types = new HashSet<MapType>();
        for (ulong seed = 0; seed < 60; seed++)
        {
            types.Add(MapGenerator.PickType(seed));
        }

        Assert.Equal(Enum.GetValues<MapType>().Length, types.Count);
    }

    [Fact]
    public void Generate_UnsupportedSize_Throws()
    {
        MapGeneratorSettings settings = new MapGeneratorSettings(size: 64, tribeCount: 2, seed: 1, MapType.Hills);

        Assert.Throws<ArgumentOutOfRangeException>(() => MapGenerator.Generate(settings));
    }

    private static IEnumerable<GameMap> GenerateCheckedMaps(MapType type)
    {
        foreach ((int size, int tribeCount) in CheckedLayouts)
        {
            for (ulong seed = 1; seed <= 3; seed++)
            {
                yield return MapGenerator.Generate(new MapGeneratorSettings(size, tribeCount, seed, type));
            }
        }
    }

    private static ulong ComputeHeightChecksum(GameMap map)
    {
        Checksum checksum = new Checksum();
        foreach (int height in map.Heightmap.Heights)
        {
            checksum.Add(height);
        }

        return checksum.Value;
    }

    private static ulong ComputeStartChecksum(GameMap map)
    {
        Checksum checksum = new Checksum();
        foreach (StartPosition start in map.StartPositions)
        {
            checksum.Add(start.Cell.X);
            checksum.Add(start.Cell.Y);
        }

        return checksum.Value;
    }

    // Flood fill over walkable cells
    private static bool[] FindReachableCells(Heightmap heightmap, Cell start)
    {
        Cell[] directions =
        {
            new Cell(1, 0), new Cell(-1, 0), new Cell(0, 1), new Cell(0, -1),
        };
        bool[] isReachable = new bool[heightmap.Grid.CellCount];
        isReachable[heightmap.Grid.GetIndex(start)] = true;
        Stack<Cell> openCells = new Stack<Cell>();
        openCells.Push(start);
        while (openCells.TryPop(out Cell cell))
        {
            foreach (Cell direction in directions)
            {
                Cell neighbor = cell + direction;
                int index = heightmap.Grid.GetIndex(neighbor);
                if (!isReachable[index] && heightmap.GetHeight(neighbor) > 0 && heightmap.CanWalk(cell, neighbor))
                {
                    isReachable[index] = true;
                    openCells.Push(neighbor);
                }
            }
        }

        return isReachable;
    }
}
