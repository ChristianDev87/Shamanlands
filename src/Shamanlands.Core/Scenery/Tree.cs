using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Scenery;

/// <summary>A tree in the center of a cell.</summary>
public sealed class Tree
{
    /// <summary>Initializes the tree.</summary>
    public Tree(int species, Cell cell, int rotation)
    {
        Species = species;
        Cell = cell;
        Rotation = rotation;
    }

    /// <summary>Gets the zero-based species. Its look depends on the level.</summary>
    public int Species { get; }

    /// <summary>Gets the cell.</summary>
    public Cell Cell { get; }

    /// <summary>Gets the rotation in quarter turns, counterclockwise as seen from above.</summary>
    public int Rotation { get; }
}
