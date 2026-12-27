using Godot;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>
/// Creates the scene nodes of terrain and start markers. The map is instanced several times because it wraps
/// around at its edges.
/// </summary>
internal sealed class TerrainRenderer
{
    // The curvature in the vertex shader moves vertices out of their bounding boxes
    private const float CurvatureCullMargin = 800;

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
        for (int i = 0; i < map.StartPositions.Count; i++)
        {
            AddStartMarker(_mapNode, map.Heightmap, map.StartPositions[i], TribeColors[i % TribeColors.Length]);
        }
    }

    private void AddTerrain(Node3D parent, Heightmap heightmap)
    {
        int size = heightmap.Grid.Size;
        TerrainMeshBuilder meshBuilder = new TerrainMeshBuilder(heightmap, _materials.Terrain);
        for (int y = 0; y < size; y += TerrainMeshBuilder.ChunkSize)
        {
            for (int x = 0; x < size; x += TerrainMeshBuilder.ChunkSize)
            {
                AddWrappedInstances(parent, meshBuilder.BuildChunk(new Cell(x, y)), new Vector3(x, 0, y), size);
            }
        }
    }

    private void AddStartMarker(Node3D parent, Heightmap heightmap, Cell cell, Color color)
    {
        CylinderMesh mesh = new CylinderMesh
        {
            Height = MarkerHeight,
            TopRadius = MarkerRadius,
            BottomRadius = MarkerRadius,
            Material = _materials.CreateMarkerMaterial(color),
        };
        float terrainHeight = (float)heightmap.GetHeight(cell) / Heightmap.UnitsPerCell;
        Vector3 position = new Vector3(cell.X + 0.5f, terrainHeight + MarkerHeight / 2, cell.Y + 0.5f);
        AddWrappedInstances(parent, mesh, position, heightmap.Grid.Size);
    }

    private static void AddWrappedInstances(Node3D parent, Mesh mesh, Vector3 position, int mapSize)
    {
        int repeatCount = (int)MathF.Ceiling(DrawDistance.Maximum / mapSize);
        for (int row = -repeatCount; row <= repeatCount; row++)
        {
            for (int column = -repeatCount; column <= repeatCount; column++)
            {
                parent.AddChild(new MeshInstance3D
                {
                    Mesh = mesh,
                    Position = position + new Vector3(column, 0, row) * mapSize,
                    ExtraCullMargin = CurvatureCullMargin,
                });
            }
        }
    }
}
