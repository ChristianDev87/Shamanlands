using Godot;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>
/// Creates the scene nodes of the terrain. Poles mark the start positions of tribes without buildings and stone circle.
/// </summary>
internal sealed class TerrainRenderer
{
    private const float MarkerHeight = 2;
    private const float MarkerRadius = 0.1f;

    private static readonly Color[] TribeColors =
    {
        new Color(0.15f, 0.35f, 0.95f), new Color(0.90f, 0.12f, 0.10f), new Color(0.95f, 0.85f, 0.10f),
        new Color(0.15f, 0.80f, 0.20f), new Color(0.10f, 0.80f, 0.85f), new Color(0.90f, 0.25f, 0.85f),
        new Color(0.95f, 0.55f, 0.10f), new Color(0.95f, 0.95f, 0.95f),
    };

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
        foreach (StartPosition start in map.StartPositions)
        {
            if (!HasObjects(map.Objects, start.Tribe))
            {
                AddStartMarker(_mapNode, map.Heightmap, start.Cell, TribeColors[start.Tribe % TribeColors.Length]);
            }
        }
    }

    private static bool HasObjects(MapObjects objects, int tribe)
    {
        foreach (Building building in objects.Buildings)
        {
            if (building.Tribe == tribe)
            {
                return true;
            }
        }

        foreach (StoneCircle circle in objects.StoneCircles)
        {
            if (circle.Tribe == tribe)
            {
                return true;
            }
        }

        return false;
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

    private void AddStartMarker(Node3D parent, Heightmap heightmap, Cell cell, Color color)
    {
        ShaderMaterial material = _materials.CreateObjectMaterial("marker");
        material.SetShaderParameter("color", color);
        CylinderMesh mesh = new CylinderMesh
        {
            Height = MarkerHeight,
            TopRadius = MarkerRadius,
            BottomRadius = MarkerRadius,
            Material = material,
        };
        float terrainHeight = (float)heightmap.GetHeight(cell) / Heightmap.UnitsPerCell;
        Vector3 position = new Vector3(cell.X + 0.5f, terrainHeight + MarkerHeight / 2, cell.Y + 0.5f);
        WrappedInstances.Add(parent, mesh, position, heightmap.Grid.Size);
    }
}
