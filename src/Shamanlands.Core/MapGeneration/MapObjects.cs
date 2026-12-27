using Shamanlands.Core.Buildings;
using Shamanlands.Core.Scenery;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Everything that stands on a map at the start of a level.</summary>
public sealed class MapObjects
{
    /// <summary>A map without objects.</summary>
    public static readonly MapObjects Empty = new MapObjects(
        Array.Empty<Building>(), Array.Empty<Tree>(), Array.Empty<StoneCircle>());

    /// <summary>Initializes the objects.</summary>
    public MapObjects(
        IReadOnlyList<Building> buildings, IReadOnlyList<Tree> trees, IReadOnlyList<StoneCircle> stoneCircles)
    {
        Buildings = buildings;
        Trees = trees;
        StoneCircles = stoneCircles;
    }

    /// <summary>Gets the buildings.</summary>
    public IReadOnlyList<Building> Buildings { get; }

    /// <summary>Gets the trees.</summary>
    public IReadOnlyList<Tree> Trees { get; }

    /// <summary>Gets the stone circles.</summary>
    public IReadOnlyList<StoneCircle> StoneCircles { get; }
}
