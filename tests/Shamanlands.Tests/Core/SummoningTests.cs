using Shamanlands.Core.People;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class SummoningTests
{
    private const int SummoningTicks = 53;

    [Fact]
    public void Tick_StoneCircle_RaisesTerrain()
    {
        World world = TestWorlds.CreateWithStoneCircle();

        TestWorlds.Run(world, 17);
        Assert.Equal(TestWorlds.FlatHeight, world.Heightmap.GetHeight(new Cell(16, 16)));

        TestWorlds.Run(world, 17);
        Assert.Equal(2 * TestWorlds.FlatHeight, world.Heightmap.GetHeight(new Cell(16, 16)));
        Assert.Equal(2 * TestWorlds.FlatHeight, world.Heightmap.GetHeight(new Cell(13, 16)));
    }

    [Fact]
    public void Tick_StoneCircle_DoesNotChangeInitialMap()
    {
        World world = TestWorlds.CreateWithStoneCircle();

        TestWorlds.Run(world, SummoningTicks);

        Assert.Equal(TestWorlds.FlatHeight, world.Map.Heightmap.GetHeight(new Cell(16, 16)));
    }

    [Fact]
    public void Tick_BravesNearby_PrayAroundShaman()
    {
        World world = TestWorlds.CreateWithStoneCircle(
            TestWorlds.CreatePerson(PersonType.Brave, 18, 16), TestWorlds.CreatePerson(PersonType.Brave, 25, 16));

        TestWorlds.Run(world, 70);

        Person worshipper = world.People[1];
        Assert.Equal(PersonActivity.Praying, worshipper.Activity);
        Assert.Equal(TestWorlds.GetCenter(15), worshipper.X);
        Assert.True(worshipper.DirectionX > 0);
        Assert.Equal(PersonActivity.Standing, world.People[2].Activity);
    }

    [Theory]
    [InlineData(18, 16, true)]
    [InlineData(14, 15, true)]
    [InlineData(19, 16, false)]
    [InlineData(16, 13, false)]
    public void Tick_Wildman_JoinsTribeInsideCircle(int column, int row, bool isConverted)
    {
        World world = TestWorlds.CreateWithStoneCircle(TestWorlds.CreateWildman(column, row));

        List<WorldEventType> events = new List<WorldEventType>();
        for (int i = 0; i < 30; i++)
        {
            world.Tick();
            events.AddRange(world.Events.Select(worldEvent => worldEvent.Type));
        }

        Assert.Equal(isConverted, world.People[1].Tribe == 0);
        Assert.Equal(isConverted, world.People[1].Type == PersonType.Brave);
        Assert.Equal(isConverted, events.Contains(WorldEventType.WildmanConverted));
    }

    [Fact]
    public void Enqueue_SummoningShaman_FinishesFirst()
    {
        World world = TestWorlds.CreateWithStoneCircle();
        Person shaman = world.People[0];
        WalkCommand command = new WalkCommand(
            tribe: 0, new int[] { shaman.Id }, TestWorlds.GetCenter(20), TestWorlds.GetCenter(16));

        world.Enqueue(command);
        TestWorlds.Run(world, SummoningTicks - 1);
        Assert.Equal(PersonActivity.Summoning, shaman.Activity);

        TestWorlds.Run(world, 1);
        Assert.Equal(PersonActivity.Standing, shaman.Activity);

        world.Enqueue(command);
        world.Tick();
        Assert.Equal(PersonActivity.Walking, shaman.Activity);
    }

    [Fact]
    public void Enqueue_PrayingBrave_DoesNotPrayAgain()
    {
        World world = TestWorlds.CreateWithStoneCircle(TestWorlds.CreatePerson(PersonType.Brave, 18, 16));
        Person brave = world.People[1];

        world.Enqueue(new WalkCommand(tribe: 0, new int[] { brave.Id }, TestWorlds.GetCenter(24), TestWorlds.GetCenter(16)));
        TestWorlds.Run(world, 200);

        Assert.Equal(PersonActivity.Standing, brave.Activity);
        Assert.Equal(24, brave.X / 1024);
    }
}
