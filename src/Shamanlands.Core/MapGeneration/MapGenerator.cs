using Shamanlands.Core.Buildings;
using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Generates random maps.</summary>
public static class MapGenerator
{
    /// <summary>Smallest supported map size.</summary>
    public const int MinSize = 128;

    /// <summary>Largest supported map size.</summary>
    public const int MaxSize = 512;

    /// <summary>Largest supported number of tribes.</summary>
    public const int MaxTribeCount = 8;

    // Decorrelates the map type from the map itself, which uses the same seed
    private const ulong TypeSeedMask = 0x4B41;

    /// <summary>Picks a map type based on a seed.</summary>
    public static MapType PickType(ulong seed)
    {
        MapType[] types = Enum.GetValues<MapType>();
        return types[new DeterministicRandom(seed ^ TypeSeedMask).Next(types.Length)];
    }

    /// <summary>
    /// Generates a map. All start positions are connected by walkable land, except on <see cref="MapType.Islands"/>.
    /// </summary>
    public static GameMap Generate(MapGeneratorSettings settings)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(settings.Size, MinSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(settings.Size, MaxSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(settings.TribeCount, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(settings.TribeCount, MaxTribeCount);

        DeterministicRandom random = new DeterministicRandom(settings.Seed);
        HeightmapBuilder heightmap = new HeightmapBuilder(settings.Size);
        IReadOnlyList<Cell> startCells = GenerateTerrain(settings, heightmap, random);
        List<StartPosition> startPositions = new List<StartPosition>();
        for (int tribe = 0; tribe < startCells.Count; tribe++)
        {
            startPositions.Add(new StartPosition(tribe, startCells[tribe]));
        }

        return new GameMap(heightmap.Build(), startPositions, Array.Empty<Building>());
    }

    private static IReadOnlyList<Cell> GenerateTerrain(
        MapGeneratorSettings settings, HeightmapBuilder heightmap, DeterministicRandom random)
    {
        LandMapGenerator landGenerator = new LandMapGenerator(heightmap, random);
        IslandMapGenerator islandGenerator = new IslandMapGenerator(heightmap, random);
        switch (settings.Type)
        {
            case MapType.Hills:
                return landGenerator.GenerateHills(settings.TribeCount);
            case MapType.Islands:
                return islandGenerator.Generate(settings.TribeCount);
            case MapType.Mountains:
                return landGenerator.GenerateMountains(settings.TribeCount);
            case MapType.Lakes:
                return landGenerator.GenerateLakes(settings.TribeCount);
            case MapType.InlandSea:
                return landGenerator.GenerateInlandSea(settings.TribeCount);
            default:
                throw new ArgumentException($"Unknown map type: {settings.Type}", nameof(settings));
        }
    }
}
