namespace Shamanlands.Core.MapGeneration;

/// <summary>Input of the map generator. Equal settings always produce the same map.</summary>
public sealed class MapGeneratorSettings
{
    /// <summary>Initializes the map generator settings.</summary>
    public MapGeneratorSettings(int size, int tribeCount, ulong seed, MapType type)
    {
        Size = size;
        TribeCount = tribeCount;
        Seed = seed;
        Type = type;
    }

    /// <summary>Gets the number of cells per side: 128, 256 or 512.</summary>
    public int Size { get; }

    /// <summary>Gets the number of tribes, 1 to 8.</summary>
    public int TribeCount { get; }

    /// <summary>Gets the seed of the random number generator.</summary>
    public ulong Seed { get; }

    /// <summary>Gets the terrain type.</summary>
    public MapType Type { get; }
}
