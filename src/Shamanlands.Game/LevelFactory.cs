using Shamanlands.Assets;
using Shamanlands.Assets.Buildings;
using Shamanlands.Assets.Levels;
using Shamanlands.Assets.Themes;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.Common;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Game;

/// <summary>Creates levels from the original campaign or from the map generator.</summary>
public static class LevelFactory
{
    /// <summary>Number of levels in the original campaign.</summary>
    public const int CampaignLevelCount = 25;

    // North-east, measured in level 2 of the original
    private const int DefaultHeading = 256;

    // Coprime to the number of themes, so that consecutive seeds use different themes and all themes are used
    private const ulong ThemeStep = 7;

    private const int PlayerTribe = 0;
    private const int FirstPlantModel = 7;
    private const int DefaultModelBankIndex = 0;

    private const int HeightScale = Heightmap.UnitsPerCell / LevelMap.HeightUnitsPerCell;
    private const int PositionScale = Heightmap.UnitsPerCell / LevelMap.PositionUnitsPerCell;

    /// <summary>Loads a level of the original campaign.</summary>
    /// <param name="installation">The original game.</param>
    /// <param name="number">Number of the level, starting with 1.</param>
    /// <exception cref="AssetException">A file is missing or invalid.</exception>
    public static Level LoadCampaignLevel(GameInstallation installation, int number)
    {
        LevelMap levelMap = LevelMapParser.Parse(installation.ReadFile($"levels/levl2{number:D3}.dat"));
        LevelHeader header = LevelHeaderParser.Parse(installation.ReadFile($"levels/levl2{number:D3}.hdr"));
        IReadOnlyList<BuildingShape> shapes = BuildingShapeParser.Parse(installation.ReadFile("objects/SHAPES.DAT"));
        ulong seed = (ulong)number;
        BuildingFactory buildingFactory = new BuildingFactory(shapes, new DeterministicRandom(seed));
        PersonFactory personFactory = new PersonFactory(new DeterministicRandom(seed));
        GameMap map = ConvertMap(levelMap, buildingFactory, personFactory, number);
        CameraPose camera = CreateCamera(header, map);
        return new Level(map, camera, header.ThemeIndex, header.ModelBankIndex, seed);
    }

    /// <summary>Generates a random level.</summary>
    public static Level Generate(MapGeneratorSettings settings)
    {
        GameMap map = AddShamans(MapGenerator.Generate(settings));
        int themeIndex = (int)(settings.Seed * ThemeStep % TerrainTheme.Count);
        return new Level(map, CreateDefaultCamera(map), themeIndex, DefaultModelBankIndex, settings.Seed);
    }

    /// <summary>Converts the map of an original level.</summary>
    public static GameMap ConvertMap(
        LevelMap levelMap, BuildingFactory buildingFactory, PersonFactory personFactory, int levelNumber)
    {
        int[] heights = new int[levelMap.Heights.Count];
        for (int i = 0; i < heights.Length; i++)
        {
            heights[i] = levelMap.Heights[i] * HeightScale;
        }

        Heightmap heightmap = new Heightmap(new Grid(LevelMap.Size), heights);

        List<StartPosition> startPositions = new List<StartPosition>();
        List<StoneCircle> stoneCircles = new List<StoneCircle>();
        List<PersonPlacement> people = new List<PersonPlacement>();
        foreach (PersonSpawn spawn in levelMap.People)
        {
            people.Add(personFactory.Create(spawn));
            if (spawn.Model != PersonSpawn.ShamanModel)
            {
                continue;
            }

            int x = spawn.X / LevelMap.PositionUnitsPerCell;
            int y = spawn.Y / LevelMap.PositionUnitsPerCell;
            Cell cell = new Cell(x, y);
            startPositions.Add(new StartPosition(spawn.Tribe, cell));
            int circleHeight = StoneCircleHeights.GetHeight(levelNumber, spawn.Tribe) * HeightScale;
            if (circleHeight > 0)
            {
                stoneCircles.Add(new StoneCircle(spawn.Tribe, cell, circleHeight));
            }
        }

        List<Building> buildings = new List<Building>();
        foreach (BuildingSpawn spawn in levelMap.Buildings)
        {
            buildings.Add(buildingFactory.Create(spawn));
        }

        List<Tree> trees = new List<Tree>();
        foreach (TreeSpawn spawn in levelMap.Trees)
        {
            // The original counts models from 1 and rotations clockwise
            trees.Add(new Tree(spawn.Model - 1, new Cell(spawn.Column, spawn.Row), (4 - spawn.Rotation) % 4));
        }

        List<Plant> plants = new List<Plant>();
        foreach (PlantSpawn spawn in levelMap.Plants)
        {
            plants.Add(new Plant(spawn.Model - FirstPlantModel, new Cell(spawn.Column, spawn.Row)));
        }

        return new GameMap(
            heightmap,
            startPositions,
            new MapObjects(people, buildings, stoneCircles, trees, plants));
    }

    /// <summary>
    /// Adds a shaman with a stone circle at each start position. As in the original campaign, the wildmen around her
    /// become her first followers.
    /// </summary>
    private static GameMap AddShamans(GameMap map)
    {
        List<PersonPlacement> people = new List<PersonPlacement>();
        List<StoneCircle> stoneCircles = new List<StoneCircle>();
        foreach (StartPosition start in map.StartPositions)
        {
            int height = StoneCircleHeights.ChooseHeight(map.Heightmap, start.Cell);
            stoneCircles.Add(new StoneCircle(start.Tribe, start.Cell, height));
            people.Add(CreatePerson(PersonType.Shaman, start.Tribe, start.Cell));
            foreach (Cell offset in StoneCircle.WorshipperOffsets)
            {
                if (map.Heightmap.IsWalkable(start.Cell + offset))
                {
                    people.Add(CreatePerson(PersonType.Wildman, Person.NoTribe, start.Cell + offset));
                }
            }
        }

        MapObjects objects = map.Objects;
        return new GameMap(
            map.Heightmap,
            map.StartPositions,
            new MapObjects(people, objects.Buildings, stoneCircles, objects.Trees, objects.Plants));
    }

    private static PersonPlacement CreatePerson(PersonType type, int tribe, Cell cell)
    {
        return new PersonPlacement(
            type,
            tribe,
            cell.X * Heightmap.UnitsPerCell + Heightmap.UnitsPerCell / 2,
            cell.Y * Heightmap.UnitsPerCell + Heightmap.UnitsPerCell / 2,
            directionX: 0,
            directionY: 1);
    }

    /// <summary>
    /// Creates a camera that looks at the start position of the player. Without one it looks at the south-west cell, like
    /// the last level of the original.
    /// </summary>
    public static CameraPose CreateDefaultCamera(GameMap map)
    {
        Cell start = new Cell(0, map.Heightmap.Grid.Size - 1);
        foreach (StartPosition startPosition in map.StartPositions)
        {
            if (startPosition.Tribe == PlayerTribe)
            {
                start = startPosition.Cell;
            }
        }

        return new CameraPose(
            start.X * Heightmap.UnitsPerCell + Heightmap.UnitsPerCell / 2,
            start.Y * Heightmap.UnitsPerCell + Heightmap.UnitsPerCell / 2,
            DefaultHeading);
    }

    private static CameraPose CreateCamera(LevelHeader header, GameMap map)
    {
        if (header.StartCamera is null)
        {
            return CreateDefaultCamera(map);
        }

        StartCamera startCamera = header.StartCamera;
        int x = startCamera.X * PositionScale;
        int y = startCamera.Y * PositionScale;
        return new CameraPose(x, y, startCamera.Heading);
    }
}
