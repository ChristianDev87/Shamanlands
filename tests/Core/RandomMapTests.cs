using Shamanlands.Core;

namespace Shamanlands.Tests;

public sealed class RandomMapTests
{
    private const int LeastCellsBetweenStarts = 30;

    private static readonly (int Size, int Tribes)[] RecordedLayouts =
        [(128, 2), (128, 4), (256, 2), (256, 3), (256, 4), (256, 6), (256, 8), (512, 2), (512, 8)];

    /// <summary>One test for every kind, so that they run side by side in the list.</summary>
    public static TheoryData<MapKind> Kinds => [.. Enum.GetValues<MapKind>()];

    [Theory]
    [MemberData(nameof(Kinds))]
    public void All_random_maps_are_the_same_as_in_the_old_project(MapKind kind)
    {
        var recording = Recording.Load("random_maps.txt");
        foreach ((int size, int tribes) in RecordedLayouts)
        {
            string scene = $"kind{(int)kind + 1}_size{size}_tribes{tribes}";
            for (int number = 1; number <= 8; number++)
            {
                MapLayout map = new RandomMap(size, tribes, (ulong)number, kind).Create();
                Assert.Equal(recording.Value(scene, number, "heights"), SumOf(map.Terrain.Heights));
                int[] starts = [.. map.Starts.SelectMany(start => new[] { start.X, start.Y })];
                Assert.Equal(recording.Value(scene, number, "starts"), SumOf(starts));
            }
        }
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Starts_keep_their_distance_and_only_islands_need_boats(MapKind kind)
    {
        (int, int)[] layouts = [(128, 2), (128, 4), (256, 3), (256, 8), (512, 8)];
        foreach ((int size, int tribes) in layouts)
        {
            for (ulong number = 1; number <= 3; number++)
            {
                MapLayout map = new RandomMap(size, tribes, number, kind).Create();
                Assert.Equal(tribes, map.Starts.Count);
                Grid grid = map.Terrain.Grid;
                bool[] isReached = ReachableFrom(map.Terrain, map.Starts[0]);
                for (int i = 1; i < map.Starts.Count; i++)
                {
                    Assert.Equal(kind != MapKind.Islands, isReached[grid.Index(map.Starts[i])]);
                    int cells = grid.CellsBetween(map.Starts[i - 1], map.Starts[i]);
                    Assert.True(cells >= LeastCellsBetweenStarts, $"{cells} cells on {size}, {tribes}, {number}");
                }
            }
        }
    }

    [Fact]
    public void Without_a_choice_every_kind_of_map_comes_up()
    {
        var kinds = Enumerable.Range(0, 60).Select(number => RandomMap.KindByChance((ulong)number)).ToHashSet();
        Assert.Equal(Enum.GetValues<MapKind>().Length, kinds.Count);
        Assert.Equal(RandomMap.KindByChance(5), RandomMap.KindByChance(5));
    }

    private static ulong SumOf(ReadOnlySpan<int> numbers)
    {
        var sum = new Checksum();
        foreach (int number in numbers)
        {
            sum.Add(number);
        }

        return sum.Value;
    }

    // Every cell one can walk to from here
    private static bool[] ReachableFrom(Terrain terrain, Cell start)
    {
        Cell[] sides = [new(1, 0), new(-1, 0), new(0, 1), new(0, -1)];
        bool[] isReached = new bool[terrain.Grid.CellCount];
        isReached[terrain.Grid.Index(start)] = true;
        var open = new Stack<Cell>([start]);
        while (open.TryPop(out Cell cell))
        {
            foreach (Cell side in sides)
            {
                Cell next = cell + side;
                int index = terrain.Grid.Index(next);
                if (!isReached[index] && terrain.Height(next) > 0 && terrain.CanStep(cell, next))
                {
                    isReached[index] = true;
                    open.Push(next);
                }
            }
        }

        return isReached;
    }
}
