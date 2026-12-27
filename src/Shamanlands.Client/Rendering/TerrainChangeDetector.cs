using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>Finds the parts of the terrain that have changed since the last frame.</summary>
internal sealed class TerrainChangeDetector
{
    private readonly Heightmap _heightmap;
    private readonly int[] _lastHeights;
    private int _lastVersion;

    /// <summary>Initializes the detector with the current terrain.</summary>
    public TerrainChangeDetector(Heightmap heightmap)
    {
        _heightmap = heightmap;
        _lastHeights = heightmap.Heights.ToArray();
        _lastVersion = heightmap.Version;
    }

    /// <summary>Returns the corners whose height has changed since the last call.</summary>
    public IReadOnlyList<Cell> FindChanges()
    {
        if (_heightmap.Version == _lastVersion)
        {
            return Array.Empty<Cell>();
        }

        _lastVersion = _heightmap.Version;
        int size = _heightmap.Grid.Size;
        List<Cell> changes = new List<Cell>();
        for (int i = 0; i < _lastHeights.Length; i++)
        {
            if (_heightmap.Heights[i] != _lastHeights[i])
            {
                _lastHeights[i] = _heightmap.Heights[i];
                changes.Add(new Cell(i % size, i / size));
            }
        }

        return changes;
    }
}
