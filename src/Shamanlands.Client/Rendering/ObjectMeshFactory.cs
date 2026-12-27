using Godot;
using Shamanlands.Assets.Models;
using GodotArray = Godot.Collections.Array;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the meshes of buildings, trees and stones.</summary>
internal sealed class ObjectMeshFactory
{
    private readonly TerrainMaterials _materials;
    private readonly ShaderMaterial _opaqueMaterial;
    private readonly ShaderMaterial _cutoutMaterial;
    private readonly ShaderMaterial _flameMaterial;

    /// <summary>Initializes the factory with the texture of all models.</summary>
    public ObjectMeshFactory(TerrainMaterials materials, ModelTexture texture)
    {
        _materials = materials;
        ImageTexture tiles = CreateTileTexture(texture);
        _opaqueMaterial = CreateBodyMaterial(tiles, isCutout: false);
        _cutoutMaterial = CreateBodyMaterial(tiles, isCutout: true);
        _flameMaterial = CreateFlameMaterial(texture);
    }

    /// <summary>Creates the mesh of a model.</summary>
    public ArrayMesh Create(Model model)
    {
        ArrayMesh mesh = new ArrayMesh();
        AddSurface(mesh, model.Opaque, _opaqueMaterial);
        AddSurface(mesh, model.Cutout, _cutoutMaterial);
        AddSurface(mesh, model.Flames, _flameMaterial);
        return mesh;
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
}
