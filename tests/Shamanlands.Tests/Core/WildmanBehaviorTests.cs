using Shamanlands.Core.Buildings;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class WildmanBehaviorTests
{
    private const int LongTime = 20000;

    [Fact]
    public void Tick_LongTime_StaysNearHome()
    {
        World world = TestWorlds.CreateFlat(PersonType.Wildman);
        Person wildman = world.People[0];
        int walkingTicks = 0;
        for (int i = 0; i < LongTime; i++)
        {
            world.Tick();
            Assert.InRange(wildman.X / 1024, 4, 12);
            Assert.InRange(wildman.Y / 1024, 4, 12);
            if (wildman.Activity == PersonActivity.Walking)
            {
                walkingTicks++;
            }
        }

        Assert.InRange(walkingTicks, LongTime / 10, LongTime / 3);
    }

    [Fact]
    public void Tick_WaterAndTreeNearby_DrinksAndEats()
    {
        int[] heights = TestWorlds.CreateFlatHeights();
        for (int i = 0; i < heights.Length; i++)
        {
            if (i / TestWorlds.Size is >= 12 and <= 16)
            {
                heights[i] = 0;
            }
        }

        PersonPlacement[] people = { TestWorlds.CreatePerson(PersonType.Wildman, 8, 8) };
        Tree[] trees = { new Tree(species: 0, new Cell(5, 5), rotation: 0) };
        World world = TestWorlds.Create(heights, people, Array.Empty<Building>(), trees);
        Person wildman = world.People[0];

        Dictionary<PersonActivity, int> longest = new Dictionary<PersonActivity, int>();
        PersonActivity previous = PersonActivity.Standing;
        int duration = 0;
        for (int i = 0; i < LongTime; i++)
        {
            world.Tick();
            if (wildman.Activity != previous)
            {
                longest[previous] = Math.Max(longest.GetValueOrDefault(previous), duration);
                previous = wildman.Activity;
                duration = 0;
            }

            duration++;
        }

        // Measured in the original
        Assert.Equal(25, longest[PersonActivity.ScoopingWater]);
        Assert.Equal(18, longest[PersonActivity.Drinking]);
        Assert.Equal(77, longest[PersonActivity.Eating]);
    }

    [Fact]
    public void Tick_Brave_DoesNotMove()
    {
        World world = TestWorlds.CreateFlat(PersonType.Brave);
        for (int i = 0; i < 500; i++)
        {
            world.Tick();
        }

        Assert.Equal(TestWorlds.GetCenter(8), world.People[0].X);
        Assert.Equal(TestWorlds.GetCenter(8), world.People[0].Y);
    }
}
