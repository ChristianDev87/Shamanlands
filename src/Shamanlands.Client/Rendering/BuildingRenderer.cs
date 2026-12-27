using Godot;
using Shamanlands.Assets.Models;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;
using GodotArray = Godot.Collections.Array;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the scene nodes of the buildings.</summary>
internal sealed class BuildingRenderer
{
    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private Node3D? _buildingsNode;

    /// <summary>Initializes the renderer.</summary>
    public BuildingRenderer(Window window, TerrainMaterials materials)
    {
        _window = window;
        _materials = materials;
    }

    /// <summary>Removes all buildings.</summary>
    public void Clear()
    {
        if (_buildingsNode is not null)
        {
            _buildingsNode.QueueFree();
            _buildingsNode = null;
        }
    }

    /// <summary>Replaces the displayed buildings.</summary>
    public void SetBuildings(GameMap map, BuildingModelLoader modelLoader, ModelTexture texture)
    {
        Clear();
        _buildingsNode = new Node3D();
        _window.AddChild(_buildingsNode);

        ImageTexture tiles = CreateTileTexture(texture);
        ShaderMaterial opaqueMaterial = CreateBodyMaterial(tiles, isCutout: false);
        ShaderMaterial cutoutMaterial = CreateBodyMaterial(tiles, isCutout: true);
        ShaderMaterial flameMaterial = CreateFlameMaterial(texture);
        Dictionary<int, ArrayMesh> meshes = new Dictionary<int, ArrayMesh>();
        foreach (Building building in map.Buildings)
        {
            int modelIndex = BuildingModelLoader.GetModelIndex(building);
            if (!meshes.TryGetValue(modelIndex, out ArrayMesh? mesh))
            {
                Model model = modelLoader.Load(modelIndex);
                mesh = new ArrayMesh();
                AddSurface(mesh, model.Opaque, opaqueMaterial);
                AddSurface(mesh, model.Cutout, cutoutMaterial);
                AddSurface(mesh, model.Flames, flameMaterial);
                meshes.Add(modelIndex, mesh);
            }

            Transform3D transform = GetTransform(building.Placement, map.Heightmap);
            WrappedInstances.Add(_buildingsNode, mesh, transform, map.Heightmap.Grid.Size);
        }
    }

    private static ImageTexture CreateTileTexture(ModelTexture texture)
    {
        return TextureFactory.Create(
            texture.Tiles,
            ModelTexture.TilesPerRow * ModelTexture.TileSize,
            ModelTexture.RowCount * ModelTexture.TileSize,
            Image.Format.Rgba8);
    }

    private ShaderMaterial CreateBodyMaterial(ImageTexture tiles, bool isCutout)
    {
        ShaderMaterial material = _materials.CreateObjectMaterial("building");
        material.SetShaderParameter("model_texture", tiles);
        material.SetShaderParameter("is_cutout", isCutout);
        return material;
    }

    private ShaderMaterial CreateFlameMaterial(ModelTexture texture)
    {
        ShaderMaterial material = _materials.CreateObjectMaterial("flame");
        material.SetShaderParameter("frame_count", ModelTexture.FlameFrameCount);
        material.SetShaderParameter("flame_texture", TextureFactory.Create(
            texture.Flames,
            ModelTexture.FlameFrameCount * ModelTexture.TileSize,
            ModelTexture.TileSize,
            Image.Format.Rgba8));
        return material;
    }

    private static void AddSurface(ArrayMesh mesh, ModelSurface surface, Material material)
    {
        if (surface.Positions.Count == 0)
        {
            return;
        }

        Vector3[] positions = new Vector3[surface.Positions.Count];
        Vector3[] normals = new Vector3[positions.Length];
        Vector2[] textureCoordinates = new Vector2[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            System.Numerics.Vector3 position = surface.Positions[i];
            System.Numerics.Vector3 normal = surface.Normals[i];
            System.Numerics.Vector2 textureCoordinate = surface.TextureCoordinates[i];
            positions[i] = new Vector3(position.X, position.Y, position.Z);
            normals[i] = new Vector3(normal.X, normal.Y, normal.Z);
            textureCoordinates[i] = new Vector2(textureCoordinate.X, textureCoordinate.Y);
        }

        GodotArray arrays = new GodotArray();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = positions;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.TexUV] = textureCoordinates;
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, material);
    }

    private static Transform3D GetTransform(BuildingPlacement placement, Heightmap heightmap)
    {
        Vector3 position = new Vector3(placement.X, GetGroundHeight(placement, heightmap), placement.Y);
        Basis basis = new Basis(Vector3.Up, placement.Rotation * Mathf.Pi / 2);
        return new Transform3D(basis, position / Heightmap.UnitsPerCell);
    }

    /// <summary>Returns the highest corner below the building. The original levels are flat there.</summary>
    private static int GetGroundHeight(BuildingPlacement placement, Heightmap heightmap)
    {
        int height = 0;
        foreach (Cell cell in placement.Cells)
        {
            height = Math.Max(height, heightmap.GetHeight(cell));
            height = Math.Max(height, heightmap.GetHeight(cell + new Cell(1, 0)));
            height = Math.Max(height, heightmap.GetHeight(cell + new Cell(0, 1)));
            height = Math.Max(height, heightmap.GetHeight(cell + new Cell(1, 1)));
        }

        return height;
    }
}
