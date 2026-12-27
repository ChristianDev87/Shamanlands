using Shamanlands.Assets;
using Shamanlands.Core.Common;
using Shamanlands.Core.People;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;
using Shamanlands.Tests.Core;

namespace Shamanlands.Tests.Game;

public sealed class CampaignMovementTests
{
    private const int SummoningTicks = 53;
    private const int AttemptsPerLevel = 500;
    private const int MaxDistance = 20 * Heightmap.UnitsPerCell;
    private const int GroupAttemptsPerLevel = 5;
    private const int MaxGroupDistance = 7 * Heightmap.UnitsPerCell;
    private const int MaxTicks = 1500;
    private const int MaxArrivalDistance = 500;
    private const int MapWidth = 128 * Heightmap.UnitsPerCell;

    public static TheoryData<int> Levels
    {
        get
        {
            return new TheoryData<int>(Enumerable.Range(1, LevelFactory.CampaignLevelCount));
        }
    }

    // Requires the original game, skipped on the build server
    [Theory]
    [MemberData(nameof(Levels))]
    public void WalkTo_RandomDestinations_EveryoneArrives(int number)
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        Level level = LevelFactory.LoadCampaignLevel(installation, number);
        World world = new World(level.Map, level.Seed);
        TestWorlds.Run(world, SummoningTicks);
        DeterministicRandom random = new DeterministicRandom(level.Seed);
        Dictionary<Person, (int X, int Y)> walkers = new Dictionary<Person, (int X, int Y)>();
        for (int i = 0; i < AttemptsPerLevel; i++)
        {
            Person person = world.People[random.Next(world.People.Count)];
            int x = person.X + random.Next(2 * MaxDistance) - MaxDistance;
            int y = person.Y + random.Next(2 * MaxDistance) - MaxDistance;
            if (person.Type != PersonType.Wildman && !walkers.ContainsKey(person) && world.WalkTo(person, x, y))
            {
                walkers.Add(person, (x, y));
            }
        }

        for (int i = 0; i < MaxTicks; i++)
        {
            world.Tick();
        }

        Assert.NotEmpty(walkers);
        foreach ((Person person, (int x, int y)) in walkers)
        {
            Assert.Equal(PersonActivity.Standing, person.Activity);
            Assert.InRange(GetDistance(person.X, x), 0, MaxArrivalDistance);
            Assert.InRange(GetDistance(person.Y, y), 0, MaxArrivalDistance);
        }
    }

    // Requires the original game, skipped on the build server
    [Theory]
    [MemberData(nameof(Levels))]
    public void Enqueue_WholeTribe_ArrivesOrRefuses(int number)
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        Level level = LevelFactory.LoadCampaignLevel(installation, number);
        World world = new World(level.Map, level.Seed);
        TestWorlds.Run(world, SummoningTicks);
        DeterministicRandom random = new DeterministicRandom(level.Seed);
        List<Person> group = world.People.Where(person => person.Tribe == GameSession.PlayerTribe).ToList();
        int[] ids = group.Select(person => person.Id).ToArray();
        Assert.NotEmpty(group);

        for (int i = 0; i < GroupAttemptsPerLevel; i++)
        {
            Person leader = group[random.Next(group.Count)];
            int x = leader.X + random.Next(MaxDistance) - MaxDistance / 2;
            int y = leader.Y + random.Next(MaxDistance) - MaxDistance / 2;
            world.Enqueue(new WalkCommand(GameSession.PlayerTribe, ids, x, y));
            for (int tick = 0; tick < MaxTicks; tick++)
            {
                world.Tick();
            }

            foreach (Person person in group.Where(person => person.Activity != PersonActivity.Refusing))
            {
                Assert.Equal(PersonActivity.Standing, person.Activity);
                Assert.InRange(GetDistance(person.X, x), 0, MaxGroupDistance);
                Assert.InRange(GetDistance(person.Y, y), 0, MaxGroupDistance);
            }
        }
    }

    private static int GetDistance(int from, int to)
    {
        int offset = (to - from) & (MapWidth - 1);
        return Math.Min(offset, MapWidth - offset);
    }
}
