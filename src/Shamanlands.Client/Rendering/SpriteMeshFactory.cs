using Godot;
using Shamanlands.Assets.Sprites;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the meshes on which sprites are drawn.</summary>
internal static class SpriteMeshFactory
{
    // Size of an image in cells, measured in the original
    private const float ImageSize = 1.27f;

    /// <summary>Adds a surface that shows one cell of a sprite atlas. The feet are at the origin.</summary>
    public static void AddSurface(
        ArrayMesh mesh, TerrainMaterials materials, string shaderName, ImageTexture atlas, bool isDirectional)
    {
        ShaderMaterial material = materials.CreateObjectMaterial(shaderName);
        material.SetShaderParameter("atlas", atlas);
        material.SetShaderParameter("columns", SpriteAtlasBuilder.Columns);
        material.SetShaderParameter("is_directional", isDirectional);

        float footOffset = (float)PersonAnimationParser.FootY / PersonAnimationParser.ImageSize - 0.5f;
        using QuadMesh quad = new QuadMesh
        {
            Size = new Vector2(ImageSize, ImageSize),
            CenterOffset = new Vector3(0, footOffset * ImageSize, 0),
        };
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, quad.GetMeshArrays());
        mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, material);
    }
}
