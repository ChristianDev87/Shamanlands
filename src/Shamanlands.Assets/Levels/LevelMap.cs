namespace Shamanlands.Assets.Levels;

/// <summary>Terrain and objects of an original level.</summary>
public sealed class LevelMap
{
    /// <summary>Initializes the level map.</summary>
    public LevelMap(
        IReadOnlyList<int> heights,
        IReadOnlyList<PersonSpawn> people,
        IReadOnlyList<BuildingSpawn> buildings,
        IReadOnlyList<TreeSpawn> trees,
        IReadOnlyList<PlantSpawn> plants)
    {
        Heights = heights;
        People = people;
        Buildings = buildings;
        Trees = trees;
        Plants = plants;
    }

    /// <summary>Gets the row-major corner heights, 256 units per cell.</summary>
    public IReadOnlyList<int> Heights { get; }

    /// <summary>Gets the people, ordered by tribe.</summary>
    public IReadOnlyList<PersonSpawn> People { get; }

    /// <summary>Gets the buildings.</summary>
    public IReadOnlyList<BuildingSpawn> Buildings { get; }

    /// <summary>Gets the trees.</summary>
    public IReadOnlyList<TreeSpawn> Trees { get; }

    /// <summary>Gets the small plants.</summary>
    public IReadOnlyList<PlantSpawn> Plants { get; }

    /// <summary>Cells per side.</summary>
    public const int Size = 128;

    /// <summary>Height units per cell.</summary>
    public const int HeightUnitsPerCell = 256;

    /// <summary>Position units per cell.</summary>
    public const int PositionUnitsPerCell = 512;
}
