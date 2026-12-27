using Godot;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the scene nodes of the terrain.</summary>
internal sealed class TerrainRenderer
{
    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private Node3D? _mapNode;

    /// <summary>Initializes the renderer.</summary>
    public TerrainRenderer(Window window, TerrainMaterials materials)
    {
        _window = window;
        _materials = materials;
    }

    /// <summary>Replaces the displayed map.</summary>
    public void SetMap(GameMap map)
    {
        if (_mapNode is not null)
        {
            _mapNode.QueueFree();
        }

        _mapNode = new Node3D();
        _window.AddChild(_mapNode);

        AddTerrain(_mapNode, map.Heightmap);
    }

    private void AddTerrain(Node3D parent, Heightmap heightmap)
    {
        int size = heightmap.Grid.Size;
        TerrainMeshBuilder meshBuilder = new TerrainMeshBuilder(heightmap, _materials.Terrain);
        for (int y = 0; y < size; y += TerrainMeshBuilder.ChunkSize)
        {
            for (int x = 0; x < size; x += TerrainMeshBuilder.ChunkSize)
            {
                WrappedInstances.Add(parent, meshBuilder.BuildChunk(new Cell(x, y)), new Vector3(x, 0, y), size);
            }
        }
    }
}
