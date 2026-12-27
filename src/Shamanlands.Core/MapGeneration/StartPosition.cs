using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Start position of a tribe.</summary>
public sealed class StartPosition
{
    /// <summary>Initializes the start position.</summary>
    public StartPosition(int tribe, Cell cell)
    {
        Tribe = tribe;
        Cell = cell;
    }

    /// <summary>Gets the tribe index.</summary>
    public int Tribe { get; }

    /// <summary>Gets the cell.</summary>
    public Cell Cell { get; }
}
