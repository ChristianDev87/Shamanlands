using Godot;
using Shamanlands.Assets.Models;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;
using GodotArray = Godot.Collections.Array;
using Tree = Shamanlands.Core.Scenery.Tree;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the scene nodes of buildings, trees and stone circles.</summary>
internal sealed class ObjectRenderer
{
    // The signs exist in the colors of the four original tribes
    private const int TribeColorCount = 4;

    // Points up to this height above the lowest point belong to the foot of a tree
    private const float FootHeight = 0.06f;

    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private Node3D? _objectsNode;

    /// <summary>Initializes the renderer.</summary>
    public ObjectRenderer(Window window, TerrainMaterials materials)
    {
        _window = window;
        _materials = materials;
    }

    /// <summary>Removes all objects.</summary>
    public void Clear()
    {
        if (_objectsNode is not null)
        {
            _objectsNode.QueueFree();
            _objectsNode = null;
        }
    }

    /// <summary>Replaces the displayed objects.</summary>
    public void SetObjects(GameMap map, ObjectModelLoader modelLoader, ModelTexture texture)
    {
        Clear();
        _objectsNode = new Node3D();
        _window.AddChild(_objectsNode);

        ImageTexture tiles = CreateTileTexture(texture);
        ShaderMaterial opaqueMaterial = CreateBodyMaterial(tiles, isCutout: false);
        ShaderMaterial cutoutMaterial = CreateBodyMaterial(tiles, isCutout: true);
        ShaderMaterial flameMaterial = CreateFlameMaterial(texture);
        TerrainSurface surface = new TerrainSurface(map.Heightmap);
        foreach (((int index, int tribe), List<Transform3D> transforms) in FindTransforms(map))
        {
            Model model = modelLoader.Load(index, tribe);
            if (ObjectModelLoader.IsTree(index))
            {
                LowerToGround(transforms, model, surface);
            }

            ArrayMesh mesh = new ArrayMesh();
            AddSurface(mesh, model.Opaque, opaqueMaterial);
            AddSurface(mesh, model.Cutout, cutoutMaterial);
            AddSurface(mesh, model.Flames, flameMaterial);
            WrappedInstances.Add(_objectsNode, mesh, transforms, map.Heightmap.Grid.Size);
        }
    }

    /// <summary>Returns the transforms of all objects, grouped by model and tribe color.</summary>
    private static Dictionary<(int Index, int Tribe), List<Transform3D>> FindTransforms(GameMap map)
    {
        Dictionary<(int Index, int Tribe), List<Transform3D>> groups =
            new Dictionary<(int Index, int Tribe), List<Transform3D>>();
        foreach (Building building in map.Objects.Buildings)
        {
            Transform3D transform = GetTransform(building.Placement, map.Heightmap);
            AddTransform(groups, (ObjectModelLoader.GetModelIndex(building), 0), transform);
        }

        TerrainSurface surface = new TerrainSurface(map.Heightmap);
        foreach (Tree tree in map.Objects.Trees)
        {
            Transform3D transform = GetTransform(tree.Cell, tree.Rotation * Mathf.Pi / 2, surface);
            AddTransform(groups, (ObjectModelLoader.GetModelIndex(tree), 0), transform);
        }

        foreach (StoneCircle circle in map.Objects.StoneCircles)
        {
            foreach (Cell offset in StoneCircle.StoneOffsets)
            {
                // The front of the model faces the center
                float angle = -Mathf.Atan2(offset.Y, offset.X) - Mathf.Pi / 2;
                Transform3D transform = GetTransform(circle.Center + offset, angle, surface);
                AddTransform(groups, (ObjectModelLoader.Stone, circle.Tribe % TribeColorCount), transform);
            }
        }

        return groups;
    }

    private static void AddTransform(
        Dictionary<(int Index, int Tribe), List<Transform3D>> groups, (int Index, int Tribe) key, Transform3D transform)
    {
        if (!groups.TryGetValue(key, out List<Transform3D>? transforms))
        {
            transforms = new List<Transform3D>();
            groups.Add(key, transforms);
        }

        transforms.Add(transform);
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
        ShaderMaterial material = _materials.CreateObjectMaterial("object");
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

    /// <summary>Returns the transform of an object in the center of a cell.</summary>
    private static Transform3D GetTransform(Cell cell, float angle, TerrainSurface surface)
    {
        float x = cell.X + 0.5f;
        float z = cell.Y + 0.5f;
        return new Transform3D(new Basis(Vector3.Up, angle), new Vector3(x, surface.GetHeight(x, z), z));
    }

    /// <summary>
    /// Lowers trees until no part of their foot is above the ground. Some trunks are slanted, so that the foot is not in
    /// the center of the cell.
    /// </summary>
    private static void LowerToGround(List<Transform3D> transforms, Model model, TerrainSurface surface)
    {
        List<Vector3> foot = FindFoot(model);
        for (int i = 0; i < transforms.Count; i++)
        {
            Transform3D transform = transforms[i];
            float gap = 0;
            foreach (Vector3 point in foot)
            {
                Vector3 position = transform * point;
                gap = Math.Max(gap, position.Y - surface.GetHeight(position.X, position.Z));
            }

            transforms[i] = new Transform3D(transform.Basis, transform.Origin + Vector3.Down * gap);
        }
    }

    private static List<Vector3> FindFoot(Model model)
    {
        List<Vector3> points = new List<Vector3>();
        float lowest = float.MaxValue;
        foreach (System.Numerics.Vector3 position in model.Opaque.Positions.Concat(model.Cutout.Positions))
        {
            points.Add(new Vector3(position.X, position.Y, position.Z));
            lowest = Math.Min(lowest, position.Y);
        }

        List<Vector3> foot = new List<Vector3>();
        foreach (Vector3 point in points)
        {
            if (point.Y < lowest + FootHeight)
            {
                foot.Add(point);
            }
        }

        return foot;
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
