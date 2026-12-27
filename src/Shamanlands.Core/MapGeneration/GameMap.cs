using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Initial state of a map.</summary>
public sealed class GameMap
{
    /// <summary>Initializes the game map.</summary>
    public GameMap(Heightmap heightmap, IReadOnlyList<StartPosition> startPositions, MapObjects objects)
    {
        Heightmap = heightmap;
        StartPositions = startPositions;
        Objects = objects;
    }

    /// <summary>Gets the terrain.</summary>
    public Heightmap Heightmap { get; }

    /// <summary>Gets the start position of each tribe.</summary>
    public IReadOnlyList<StartPosition> StartPositions { get; }

    /// <summary>Gets the buildings and the scenery.</summary>
    public MapObjects Objects { get; }
}
