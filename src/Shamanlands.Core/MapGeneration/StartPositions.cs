using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Start positions of all tribes on a map.</summary>
internal sealed class StartPositions
{
    /// <summary>Initializes the start positions.</summary>
    public StartPositions(IReadOnlyList<Cell> cells, int clearance)
    {
        Cells = cells;
        Clearance = clearance;
    }

    /// <summary>Gets the start positions, one per tribe.</summary>
    public IReadOnlyList<Cell> Cells { get; }

    /// <summary>Gets the free radius around each start position in cells.</summary>
    public int Clearance { get; }
}
