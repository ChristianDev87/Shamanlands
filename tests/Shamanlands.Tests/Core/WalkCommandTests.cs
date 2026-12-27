using Shamanlands.Core.Buildings;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class WalkCommandTests
{
    [Fact]
    public void Tick_GroupCommand_EveryoneGetsOwnPlace()
    {
        World world = CreateWorldWithGroup(TestWorlds.CreateFlatHeights(), Array.Empty<Building>());

        world.Enqueue(CreateCommand(world, tribe: 0, column: 20, row: 20));
        Run(world, 250);

        HashSet<(int X, int Y)> places = new HashSet<(int X, int Y)>();
        foreach (Person person in world.People)
        {
            Assert.Equal(PersonActivity.Standing, person.Activity);
            Assert.InRange(person.X / 1024, 18, 22);
            Assert.InRange(person.Y / 1024, 18, 22);
            Assert.True(places.Add((person.X / 512, person.Y / 512)));
        }
    }

    [Fact]
    public void Enqueue_BeforeTick_ChangesNothing()
    {
        World world = TestWorlds.CreateFlat(PersonType.Brave);

        world.Enqueue(CreateCommand(world, tribe: 0, column: 20, row: 20));

        Assert.Equal(PersonActivity.Standing, world.People[0].Activity);
    }

    [Fact]
    public void Tick_CommandOfOtherTribe_IsIgnored()
    {
        World world = TestWorlds.CreateFlat(PersonType.Brave);

        world.Enqueue(CreateCommand(world, tribe: 1, column: 20, row: 20));
        world.Tick();

        Assert.Equal(PersonActivity.Standing, world.People[0].Activity);
    }

    [Fact]
    public void Tick_UnknownPerson_IsIgnored()
    {
        World world = TestWorlds.CreateFlat(PersonType.Brave);

        world.Enqueue(new WalkCommand(tribe: 0, new int[] { -1, 7 }, 0, 0));
        world.Tick();

        Assert.Equal(PersonActivity.Standing, world.People[0].Activity);
    }

    [Fact]
    public void Tick_DestinationFarInWater_RefusesUntilNextCommand()
    {
        World world = CreateWorldWithGroup(CreateHeightsWithLake(), Array.Empty<Building>());

        world.Enqueue(CreateCommand(world, tribe: 0, column: 20, row: 8));
        world.Tick();

        Assert.All(world.People, person => Assert.Equal(PersonActivity.Refusing, person.Activity));

        world.Enqueue(CreateCommand(world, tribe: 0, column: 10, row: 20));
        world.Tick();

        Assert.All(world.People, person => Assert.Equal(PersonActivity.Walking, person.Activity));
    }

    [Fact]
    public void Tick_DestinationNextToShore_WalksToShore()
    {
        World world = CreateWorldWithGroup(CreateHeightsWithLake(), Array.Empty<Building>());

        world.Enqueue(CreateCommand(world, tribe: 0, column: 16, row: 8));
        Run(world, 250);

        foreach (Person person in world.People)
        {
            Assert.Equal(PersonActivity.Standing, person.Activity);
            Assert.True(world.Map.Heightmap.IsWalkable(new Cell(person.X / 1024, person.Y / 1024)));
        }
    }

    [Fact]
    public void Tick_DestinationInsideBuilding_WalksToItsEdge()
    {
        List<Cell> cells = new List<Cell>();
        for (int i = 0; i < 25; i++)
        {
            cells.Add(new Cell(18 + i % 5, 18 + i / 5));
        }

        Building building = TestWorlds.CreateBuilding(cells.ToArray());
        World world = CreateWorldWithGroup(TestWorlds.CreateFlatHeights(), new Building[] { building });

        world.Enqueue(CreateCommand(world, tribe: 0, column: 20, row: 20));
        Run(world, 300);

        foreach (Person person in world.People)
        {
            Cell cell = new Cell(person.X / 1024, person.Y / 1024);
            Assert.Equal(PersonActivity.Standing, person.Activity);
            Assert.DoesNotContain(cell, cells);
            Assert.InRange(cell.X, 13, 27);
            Assert.InRange(cell.Y, 13, 27);
        }
    }

    private static World CreateWorldWithGroup(int[] heights, Building[] buildings)
    {
        List<PersonPlacement> people = new List<PersonPlacement>();
        for (int i = 0; i < 20; i++)
        {
            people.Add(TestWorlds.CreatePerson(PersonType.Brave, 5 + i % 5, 6 + i / 5));
        }

        return TestWorlds.Create(heights, people.ToArray(), buildings, Array.Empty<Tree>());
    }

    private static int[] CreateHeightsWithLake()
    {
        int[] heights = TestWorlds.CreateFlatHeights();
        for (int i = 0; i < heights.Length; i++)
        {
            if (i % TestWorlds.Size is >= 16 and <= 26)
            {
                heights[i] = 0;
            }
        }

        return heights;
    }

    private static WalkCommand CreateCommand(World world, int tribe, int column, int row)
    {
        int[] ids = world.People.Select(person => person.Id).ToArray();
        return new WalkCommand(tribe, ids, TestWorlds.GetCenter(column), TestWorlds.GetCenter(row));
    }

    private static void Run(World world, int tickCount)
    {
        for (int i = 0; i < tickCount; i++)
        {
            world.Tick();
        }
    }
}
