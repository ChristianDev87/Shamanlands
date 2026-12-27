using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Scenery;

/// <summary>A small plant in the center of a cell. It has no effect on the game.</summary>
public sealed class Plant
{
    /// <summary>Initializes the plant.</summary>
    public Plant(int species, Cell cell)
    {
        Species = species;
        Cell = cell;
    }

    /// <summary>Gets the zero-based species: grass or cattail.</summary>
    public int Species { get; }

    /// <summary>Gets the cell.</summary>
    public Cell Cell { get; }
}
