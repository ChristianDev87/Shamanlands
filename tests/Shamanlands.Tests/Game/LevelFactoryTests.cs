using Shamanlands.Assets;
using Shamanlands.Assets.Buildings;
using Shamanlands.Assets.Levels;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.Common;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;
using Shamanlands.Tests.Core;

namespace Shamanlands.Tests.Game;

public sealed class LevelFactoryTests
{
    [Fact]
    public void ConvertMap_OriginalMap_ConvertsUnits()
    {
        int[] heights = new int[LevelMap.Size * LevelMap.Size];
        heights[1] = LevelMap.HeightUnitsPerCell;
        PersonSpawn[] people =
        {
            new PersonSpawn(model: 2, tribe: 0, x: 512, y: 512),
            new PersonSpawn(PersonSpawn.ShamanModel, tribe: 2, x: 2688, y: 512),
        };
        LevelMap levelMap = new LevelMap(
            heights,
            people,
            Array.Empty<BuildingSpawn>(),
            Array.Empty<TreeSpawn>(),
            Array.Empty<PlantSpawn>());
        BuildingFactory buildingFactory = new BuildingFactory(Array.Empty<BuildingShape>(), new DeterministicRandom(1));
        PersonFactory personFactory = new PersonFactory(new DeterministicRandom(1));

        GameMap map = LevelFactory.ConvertMap(levelMap, buildingFactory, personFactory, levelNumber: 1);

        Assert.Equal(Heightmap.UnitsPerCell, map.Heightmap.GetHeight(new Cell(1, 0)));
        StartPosition start = Assert.Single(map.StartPositions);
        Assert.Equal(2, start.Tribe);
        Assert.Equal(new Cell(5, 1), start.Cell);
    }

    [Fact]
    public void CreateDefaultCamera_SeveralTribes_ShowsPlayer()
    {
        Grid grid = new Grid(8);
        StartPosition[] starts = { new StartPosition(0, new Cell(2, 3)), new StartPosition(1, new Cell(6, 6)) };
        GameMap map = new GameMap(new Heightmap(grid, new int[grid.CellCount]), starts, MapObjects.Empty);

        CameraPose camera = LevelFactory.CreateDefaultCamera(map);

        Assert.Equal(2560, camera.X);
        Assert.Equal(3584, camera.Y);
        Assert.Equal(256, camera.Heading);
    }

    [Fact]
    public void CreateDefaultCamera_NoPlayer_ShowsSouthWestCell()
    {
        Grid grid = new Grid(8);
        StartPosition[] starts = { new StartPosition(1, new Cell(6, 6)) };
        GameMap map = new GameMap(new Heightmap(grid, new int[grid.CellCount]), starts, MapObjects.Empty);

        CameraPose camera = LevelFactory.CreateDefaultCamera(map);

        Assert.Equal(512, camera.X);
        Assert.Equal(7 * 1024 + 512, camera.Y);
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

    // Requires the original game, skipped on the build server
    [Fact]
    public void LoadCampaignLevel_InstalledGame_PlacesAllBuildingsOnFlatTerrain()
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        int buildingCount = 0;
        for (int number = 1; number <= LevelFactory.CampaignLevelCount; number++)
        {
            GameMap map = LevelFactory.LoadCampaignLevel(installation, number).Map;
            foreach (Building building in map.Objects.Buildings)
            {
                buildingCount++;
                foreach (Cell cell in building.Placement.Cells)
                {
                    // Boat huts have a corner in the water, which is one height step of the original lower
                    Assert.InRange(map.Heightmap.GetHeightRange(cell), 0, 4);
                }
            }
        }

        Assert.Equal(593, buildingCount);
    }

    // Requires the original game, skipped on the build server
    [Fact]
    public void LoadCampaignLevel_InstalledGame_PlacesAllPeopleAndScenery()
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        int personCount = 0;
        int plantCount = 0;
        int treeCount = 0;
        int circleCount = 0;
        for (int number = 1; number <= LevelFactory.CampaignLevelCount; number++)
        {
            GameMap map = LevelFactory.LoadCampaignLevel(installation, number).Map;
            personCount += map.Objects.People.Count;
            plantCount += map.Objects.Plants.Count;
            treeCount += map.Objects.Trees.Count;
            foreach (StoneCircle circle in map.Objects.StoneCircles)
            {
                circleCount++;
                Assert.True(circle.Height > 0);
            }
        }

        Assert.Equal(3584, personCount);
        Assert.Equal(51, plantCount);
        Assert.Equal(2589, treeCount);
        Assert.Equal(64, circleCount);
    }

    [Fact]
    public void Generate_RandomMap_AddsShamanWithWildmenAndStoneCircleForEachTribe()
    {
        Level level = LevelFactory.Generate(new MapGeneratorSettings(size: 128, tribeCount: 3, seed: 5, MapType.Hills));

        Assert.Equal(3, level.Map.Objects.People.Count(person => person.Type == PersonType.Shaman));
        Assert.Equal(24, level.Map.Objects.People.Count(person => person.Type == PersonType.Wildman));
        Assert.Equal(3, level.Map.Objects.StoneCircles.Count);

        World world = new World(level.Map, level.Seed);
        TestWorlds.Run(world, 60);

        Assert.DoesNotContain(world.People, person => person.Type == PersonType.Wildman);
        Assert.All(world.People, person => Assert.InRange(person.Tribe, 0, 2));
    }
}
