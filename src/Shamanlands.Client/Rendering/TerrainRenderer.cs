using Godot;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the scene nodes of the terrain.</summary>
internal sealed class TerrainRenderer
{
    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private readonly Dictionary<Cell, ArrayMesh> _chunks = new Dictionary<Cell, ArrayMesh>();
    private Node3D? _mapNode;
    private TerrainMeshBuilder? _meshBuilder;
    private Grid? _grid;

    /// <summary>Initializes the renderer.</summary>
    public TerrainRenderer(Window window, TerrainMaterials materials)
    {
        _window = window;
        _materials = materials;
    }

    /// <summary>Replaces the displayed terrain.</summary>
    public void SetTerrain(Heightmap heightmap)
    {
        if (_mapNode is not null)
        {
            _mapNode.QueueFree();
        }

        _mapNode = new Node3D();
        _window.AddChild(_mapNode);
        _chunks.Clear();
        _grid = heightmap.Grid;
        _meshBuilder = new TerrainMeshBuilder(heightmap, _materials.Terrain);
        int size = heightmap.Grid.Size;
        for (int y = 0; y < size; y += TerrainMeshBuilder.ChunkSize)
        {
            for (int x = 0; x < size; x += TerrainMeshBuilder.ChunkSize)
            {
                ArrayMesh mesh = new ArrayMesh();
                _meshBuilder.BuildChunk(mesh, new Cell(x, y));
                _chunks.Add(new Cell(x, y), mesh);
                WrappedInstances.Add(_mapNode, mesh, new Vector3(x, 0, y), size);
            }
        }
    }

    /// <summary>Rebuilds the chunks around changed corners.</summary>
    public void Update(IReadOnlyList<Cell> corners)
    {
        if (_meshBuilder is null || _grid is null)
        {
            return;
        }

        // The corners at the edges belong to several chunks
        HashSet<Cell> origins = new HashSet<Cell>();
        foreach (Cell corner in corners)
        {
            origins.Add(GetChunkOrigin(corner, _grid));
            origins.Add(GetChunkOrigin(corner + new Cell(-1, 0), _grid));
            origins.Add(GetChunkOrigin(corner + new Cell(0, -1), _grid));
            origins.Add(GetChunkOrigin(corner + new Cell(-1, -1), _grid));
        }

        foreach (Cell origin in origins)
        {
            _meshBuilder.BuildChunk(_chunks[origin], origin);
        }
    }

    private static Cell GetChunkOrigin(Cell corner, Grid grid)
    {
        int index = grid.GetIndex(corner);
        int x = index % grid.Size;
        int y = index / grid.Size;
        return new Cell(x - x % TerrainMeshBuilder.ChunkSize, y - y % TerrainMeshBuilder.ChunkSize);
    }
}
