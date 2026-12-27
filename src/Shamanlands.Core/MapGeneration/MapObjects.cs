using Shamanlands.Core.Buildings;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Everything that stands on a map at the start of a level.</summary>
public sealed class MapObjects
{
    /// <summary>A map without objects.</summary>
    public static readonly MapObjects Empty = new MapObjects(
        Array.Empty<PersonPlacement>(),
        Array.Empty<Building>(),
        Array.Empty<StoneCircle>(),
        Array.Empty<Tree>(),
        Array.Empty<Plant>());

    /// <summary>Initializes the objects.</summary>
    public MapObjects(
        IReadOnlyList<PersonPlacement> people,
        IReadOnlyList<Building> buildings,
        IReadOnlyList<StoneCircle> stoneCircles,
        IReadOnlyList<Tree> trees,
        IReadOnlyList<Plant> plants)
    {
        People = people;
        Buildings = buildings;
        Trees = trees;
        StoneCircles = stoneCircles;
        Plants = plants;
    }

    /// <summary>Gets the people.</summary>
    public IReadOnlyList<PersonPlacement> People { get; }

    /// <summary>Gets the buildings.</summary>
    public IReadOnlyList<Building> Buildings { get; }

    /// <summary>Gets the trees.</summary>
    public IReadOnlyList<Tree> Trees { get; }

    /// <summary>Gets the stone circles.</summary>
    public IReadOnlyList<StoneCircle> StoneCircles { get; }

    /// <summary>Gets the small plants.</summary>
    public IReadOnlyList<Plant> Plants { get; }
}
