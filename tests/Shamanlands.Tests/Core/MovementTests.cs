using Shamanlands.Core.Buildings;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class MovementTests
{
    private const int ArrivalDistance = 90;

    [Fact]
    public void WalkTo_FlatTerrain_ReachesDestination()
    {
        World world = TestWorlds.CreateFlat(PersonType.Brave);
        Person person = world.People[0];
        int x = TestWorlds.GetCenter(14);
        int y = TestWorlds.GetCenter(11);

        Assert.True(world.WalkTo(person, x, y));
        TestWorlds.RunUntilArrival(world, person, maxTicks: 100);

        Assert.InRange(person.X, x - ArrivalDistance, x + ArrivalDistance);
        Assert.InRange(person.Y, y - ArrivalDistance, y + ArrivalDistance);
        Assert.Equal(PersonActivity.Standing, person.Activity);
    }

    [Fact]
    public void WalkTo_AcrossEdgeOfMap_TakesShortWay()
    {
        World world = TestWorlds.CreateFlat(PersonType.Brave);
        Person person = world.People[0];

        // 8 cells to the west instead of 24 to the east
        Assert.True(world.WalkTo(person, TestWorlds.GetCenter(TestWorlds.Size), TestWorlds.GetCenter(8)));

        Assert.InRange(TestWorlds.RunUntilArrival(world, person, maxTicks: 200), 40, 56);
    }

    [Theory]
    [InlineData(PersonType.Wildman, 80)]
    [InlineData(PersonType.Brave, 140)]
    [InlineData(PersonType.Shaman, 116)]
    public void Tick_FlatTerrain_WalksWithMeasuredSpeed(PersonType type, int baseSpeed)
    {
        World world = TestWorlds.CreateFlat(type);
        Person person = world.People[0];
        world.WalkTo(person, TestWorlds.GetCenter(16), TestWorlds.GetCenter(8));

        world.Tick();

        Assert.InRange(person.X - person.PreviousX, baseSpeed * 17 / 16 - 1, baseSpeed * 21 / 16);
    }

    [Fact]
    public void Tick_Uphill_IsSlowerThanDownhill()
    {
        int[] heights = TestWorlds.CreateFlatHeights();
        for (int i = 0; i < heights.Length; i++)
        {
            // Rises to the east and falls again
            heights[i] += Math.Min(i % TestWorlds.Size, TestWorlds.Size - i % TestWorlds.Size) * 400;
        }

        PersonPlacement[] people = { TestWorlds.CreatePerson(PersonType.Brave, 8, 8) };
        World world = TestWorlds.Create(heights, people, Array.Empty<Building>(), Array.Empty<Tree>());
        Person person = world.People[0];

        world.WalkTo(person, TestWorlds.GetCenter(13), TestWorlds.GetCenter(8));
        int uphillTicks = TestWorlds.RunUntilArrival(world, person, maxTicks: 200);
        world.WalkTo(person, TestWorlds.GetCenter(8), TestWorlds.GetCenter(8));
        int downhillTicks = TestWorlds.RunUntilArrival(world, person, maxTicks: 200);

        // (1 + 400 / 1080) / (1 - 400 / 1080) is about 2.2
        Assert.InRange((double)uphillTicks / downhillTicks, 1.9, 2.5);
    }

    [Fact]
    public void WalkTo_BehindBuilding_WalksAround()
    {
        Building wall = TestWorlds.CreateBuilding(new Cell(11, 6), new Cell(11, 7), new Cell(11, 8), new Cell(11, 9));
        World world = TestWorlds.CreateFlat(PersonType.Brave, wall);
        Person person = world.People[0];
        world.WalkTo(person, TestWorlds.GetCenter(14), TestWorlds.GetCenter(8));

        for (int i = 0; i < 150 && person.Activity == PersonActivity.Walking; i++)
        {
            world.Tick();
            Assert.False(person.X / 1024 == 11 && person.Y / 1024 is >= 6 and <= 9, "Walks through the building");
        }

        Assert.Equal(14, person.X / 1024);
        Assert.Equal(PersonActivity.Standing, person.Activity);
    }

    [Fact]
    public void WalkTo_FromInsideOfBuilding_LeavesIt()
    {
        Building building = TestWorlds.CreateBuilding(
            new Cell(7, 7), new Cell(8, 7), new Cell(9, 7), new Cell(7, 8), new Cell(8, 8), new Cell(9, 8));
        World world = TestWorlds.CreateFlat(PersonType.Brave, building);
        Person person = world.People[0];

        Assert.True(world.WalkTo(person, TestWorlds.GetCenter(8), TestWorlds.GetCenter(12)));
        Assert.NotEqual(int.MaxValue, TestWorlds.RunUntilArrival(world, person, maxTicks: 150));

        Assert.Equal(12, person.Y / 1024);
    }

    [Fact]
    public void WalkTo_FromWater_WadesToLand()
    {
        int[] heights = TestWorlds.CreateFlatHeights();
        for (int i = 0; i < heights.Length; i++)
        {
            if (i % TestWorlds.Size is >= 5 and <= 11)
            {
                heights[i] = 0;
            }
        }

        PersonPlacement[] people = { TestWorlds.CreatePerson(PersonType.Wildman, 9, 8) };
        World world = TestWorlds.Create(heights, people, Array.Empty<Building>(), Array.Empty<Tree>());
        Person person = world.People[0];

        Assert.True(world.WalkTo(person, TestWorlds.GetCenter(14), TestWorlds.GetCenter(8)));
        while (person.Activity == PersonActivity.Walking && world.CurrentTick < 200)
        {
            world.Tick();
        }

        Assert.Equal(14, person.X / 1024);
    }

    [Fact]
    public void WalkTo_UnreachableDestination_ReturnsFalse()
    {
        int[] heights = TestWorlds.CreateFlatHeights();
        for (int i = 0; i < heights.Length; i++)
        {
            int distance = Math.Max(Math.Abs(i % TestWorlds.Size - 20), Math.Abs(i / TestWorlds.Size - 20));
            if (distance is > 2 and <= 5)
            {
                heights[i] = 0;
            }
        }

        PersonPlacement[] people = { TestWorlds.CreatePerson(PersonType.Brave, 8, 8) };
        World world = TestWorlds.Create(heights, people, Array.Empty<Building>(), Array.Empty<Tree>());

        Assert.False(world.WalkTo(world.People[0], TestWorlds.GetCenter(20), TestWorlds.GetCenter(20)));
        Assert.Equal(PersonActivity.Standing, world.People[0].Activity);
    }

    [Fact]
    public void Tick_PeopleAtSamePosition_MoveApart()
    {
        PersonPlacement[] people =
        {
            TestWorlds.CreatePerson(PersonType.Brave, 8, 8), TestWorlds.CreatePerson(PersonType.Brave, 8, 8),
        };
        World world = TestWorlds.Create(
            TestWorlds.CreateFlatHeights(), people, Array.Empty<Building>(), Array.Empty<Tree>());

        for (int i = 0; i < 40; i++)
        {
            world.Tick();
        }

        Assert.InRange(Math.Abs(world.People[0].X - world.People[1].X), 400, 480);
    }
}
