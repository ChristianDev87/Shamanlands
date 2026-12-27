namespace Shamanlands.Assets.Levels;

/// <summary>Terrain and start positions of an original level.</summary>
public sealed class LevelMap
{
    /// <summary>Initializes the level map.</summary>
    public LevelMap(IReadOnlyList<int> heights, IReadOnlyList<ShamanSpawn> shamans)
    {
        Heights = heights;
        Shamans = shamans;
    }

    /// <summary>Gets the row-major corner heights, 256 units per cell.</summary>
    public IReadOnlyList<int> Heights { get; }

    /// <summary>Gets the shamans, ordered by tribe.</summary>
    public IReadOnlyList<ShamanSpawn> Shamans { get; }

    /// <summary>Cells per side.</summary>
    public const int Size = 128;

    /// <summary>Height units per cell.</summary>
    public const int HeightUnitsPerCell = 256;

    /// <summary>Position units per cell.</summary>
    public const int PositionUnitsPerCell = 512;
}
