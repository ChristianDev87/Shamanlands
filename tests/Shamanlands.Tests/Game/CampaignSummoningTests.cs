using Shamanlands.Assets;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;
using Shamanlands.Tests.Core;

namespace Shamanlands.Tests.Game;

public sealed class CampaignSummoningTests
{
    // Requires the original game, skipped on the build server
    [Theory]
    [MemberData(nameof(CampaignMovementTests.Levels), MemberType = typeof(CampaignMovementTests))]
    public void Tick_StartOfLevel_FinishesAllStoneCircles(int number)
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        Level level = LevelFactory.LoadCampaignLevel(installation, number);
        World world = new World(level.Map, level.Seed);

        TestWorlds.Run(world, 80);

        Assert.DoesNotContain(world.People, person => person.Activity == PersonActivity.Summoning);
        foreach (StoneCircle circle in level.Map.Objects.StoneCircles)
        {
            foreach (Cell offset in StoneCircle.StoneOffsets)
            {
                Assert.Equal(circle.Height, world.Heightmap.GetHeight(circle.Center + new Cell(offset.X / 3, offset.Y / 3)));
            }
        }
    }
}
