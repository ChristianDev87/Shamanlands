using Shamanlands.Assets;
using Shamanlands.Assets.Levels;
using Shamanlands.Assets.Themes;
using Shamanlands.Core.MapGeneration;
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
        GameMap map = ConvertMap(levelMap);
        CameraPose camera = CreateCamera(header, map);
        return new Level(map, camera, header.ThemeIndex, seed: (ulong)number);
    }

    /// <summary>Generates a random level.</summary>
    public static Level Generate(MapGeneratorSettings settings)
    {
        GameMap map = MapGenerator.Generate(settings);
        int themeIndex = (int)(settings.Seed * ThemeStep % TerrainTheme.Count);
        return new Level(map, CreateDefaultCamera(map), themeIndex, settings.Seed);
    }

    /// <summary>Converts the map of an original level.</summary>
    public static GameMap ConvertMap(LevelMap levelMap)
    {
        int[] heights = new int[levelMap.Heights.Count];
        for (int i = 0; i < heights.Length; i++)
        {
            heights[i] = levelMap.Heights[i] * HeightScale;
        }

        Heightmap heightmap = new Heightmap(new Grid(LevelMap.Size), heights);

        List<Cell> startPositions = new List<Cell>();
        foreach (ShamanSpawn shaman in levelMap.Shamans)
        {
            int x = shaman.X / LevelMap.PositionUnitsPerCell;
            int y = shaman.Y / LevelMap.PositionUnitsPerCell;
            startPositions.Add(new Cell(x, y));
        }

        return new GameMap(heightmap, startPositions);
    }

    /// <summary>Creates a camera that looks at the start position of the first tribe.</summary>
    public static CameraPose CreateDefaultCamera(GameMap map)
    {
        Cell start = new Cell(0, 0);
        if (map.StartPositions.Count > 0)
        {
            start = map.StartPositions[0];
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
