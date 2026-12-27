using Shamanlands.Assets;
using Shamanlands.Assets.Models;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;

namespace Shamanlands.Tests.Game;

public sealed class BuildingModelLoaderTests
{
    [Theory]
    [InlineData(BuildingType.GuardTower, 3, 0, 0, 82)]
    [InlineData(BuildingType.Hut, 0, 0, 0, 107)]
    [InlineData(BuildingType.Hut, 1, 2, 2, 136)]
    [InlineData(BuildingType.Vault, Building.NoTribe, 0, 0, 152)]
    public void GetModelIndex_Building_ReturnsExpected(BuildingType type, int tribe, int level, int style, int expected)
    {
        BuildingPlacement placement = new BuildingPlacement(0, 0, 0, Array.Empty<Cell>());

        Assert.Equal(expected, BuildingModelLoader.GetModelIndex(new Building(type, tribe, level, style, placement)));
    }

    // Requires the original game, skipped on the build server
    [Fact]
    public void Load_InstalledGame_LoadsAllBuildingsOfTheCampaign()
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        for (int number = 1; number <= LevelFactory.CampaignLevelCount; number++)
        {
            Level level = LevelFactory.LoadCampaignLevel(installation, number);
            BuildingModelLoader loader = new BuildingModelLoader(installation, level.ModelBankIndex);
            foreach (Building building in level.Map.Buildings)
            {
                Model model = loader.Load(BuildingModelLoader.GetModelIndex(building));

                float height = model.Opaque.Positions.Concat(model.Cutout.Positions).Max(position => position.Y);
                Assert.InRange(height, 1.0f, 4.1f);
            }
        }
    }
}
