using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Initial state of a map.</summary>
public sealed class GameMap
{
    /// <summary>Initializes the game map.</summary>
    public GameMap(Heightmap heightmap, IReadOnlyList<Cell> startPositions)
    {
        Heightmap = heightmap;
        StartPositions = startPositions;
    }

    /// <summary>Gets the terrain.</summary>
    public Heightmap Heightmap { get; }

    /// <summary>Gets the start position of each tribe.</summary>
    public IReadOnlyList<Cell> StartPositions { get; }
}
