using Shamanlands.Assets;
using Shamanlands.Assets.Levels;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;

namespace Shamanlands.Tests.Game;

public sealed class LevelFactoryTests
{
    [Fact]
    public void ConvertMap_OriginalMap_ConvertsUnits()
    {
        int[] heights = new int[LevelMap.Size * LevelMap.Size];
        heights[1] = LevelMap.HeightUnitsPerCell;
        LevelMap levelMap = new LevelMap(heights, new ShamanSpawn[] { new ShamanSpawn(tribe: 0, x: 2688, y: 512) });

        GameMap map = LevelFactory.ConvertMap(levelMap);

        Assert.Equal(Heightmap.UnitsPerCell, map.Heightmap.GetHeight(new Cell(1, 0)));
        Assert.Equal(new Cell[] { new Cell(5, 1) }, map.StartPositions);
    }

    [Fact]
    public void CreateDefaultCamera_SeveralTribes_ShowsFirstTribe()
    {
        Grid grid = new Grid(8);
        GameMap map = new GameMap(new Heightmap(grid, new int[grid.CellCount]), new Cell[] { new Cell(2, 3), new Cell(6, 6) });

        CameraPose camera = LevelFactory.CreateDefaultCamera(map);

        Assert.Equal(2560, camera.X);
        Assert.Equal(3584, camera.Y);
        Assert.Equal(256, camera.Heading);
    }

    // Requires the original game, skipped on the build server
    [Fact]
    public void LoadCampaignLevel_InstalledGame_LoadsAllLevels()
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        for (int number = 1; number <= LevelFactory.CampaignLevelCount; number++)
        {
            Level level = LevelFactory.LoadCampaignLevel(installation, number);

            Assert.NotEmpty(level.Map.StartPositions);
            Assert.InRange(level.Map.Heightmap.Heights.ToArray().Max(), 1, 4 * Heightmap.UnitsPerCell);
        }
    }
}
