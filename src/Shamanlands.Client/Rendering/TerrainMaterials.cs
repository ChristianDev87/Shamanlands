using Godot;
using Shamanlands.Assets.Models;
using Shamanlands.Assets.Themes;

namespace Shamanlands.Client.Rendering;

/// <summary>Owns the materials that depend on the map, the terrain theme and the camera.</summary>
internal sealed class TerrainMaterials
{
    private readonly ShaderMaterial[] _surfaceMaterials;
    private readonly List<ShaderMaterial> _objectMaterials = new List<ShaderMaterial>();

    /// <summary>Loads the shaders.</summary>
    public TerrainMaterials()
    {
        Terrain = CreateMaterial("terrain");
        Globe = CreateMaterial("globe");
        _surfaceMaterials = new ShaderMaterial[] { Terrain, Globe };
        SetDrawDistance(Terrain);
    }

    /// <summary>Gets the material of land and sea.</summary>
    public ShaderMaterial Terrain { get; }

    /// <summary>Gets the material of the globe view.</summary>
    public ShaderMaterial Globe { get; }

    /// <summary>Creates a material for objects on the map. It is valid until the map changes.</summary>
    public ShaderMaterial CreateObjectMaterial(string shaderName)
    {
        ShaderMaterial material = CreateMaterial(shaderName);
        SetDrawDistance(material);
        _objectMaterials.Add(material);
        return material;
    }

    /// <summary>Uses the terrain data of a map.</summary>
    public void SetMap(TerrainTextures textures, int mapSize)
    {
        _objectMaterials.Clear();
        SetSurfaceParameter("map_size", (float)mapSize);
        SetSurfaceParameter("height_map", textures.HeightMap);
        SetSurfaceParameter("land_cells", textures.LandCells);
        SetSurfaceParameter("shading_map", textures.ShadingMap);
    }

    /// <summary>Uploads the color tables and textures of a theme.</summary>
    public void SetTheme(TerrainTheme theme)
    {
        const int TextureSize = TerrainTheme.TextureSize;
        SetSurfaceParameter("color_index_table", TextureFactory.Create(
            theme.ColorIndices, TerrainTheme.ShadeCount, TerrainTheme.HeightCount, Image.Format.R8));
        SetSurfaceParameter("color_table", TextureFactory.Create(
            theme.Colors, TerrainTheme.ShadeCount, TerrainTheme.HeightCount, Image.Format.Rgb8));
        SetSurfaceParameter("cliff_color_table", TextureFactory.Create(
            theme.CliffColors, TerrainTheme.CliffColorCount, TerrainTheme.SlopeCount, Image.Format.Rgb8));
        SetSurfaceParameter("detail_texture", TextureFactory.Create(
            theme.DetailTexture, TextureSize, TextureSize, Image.Format.R8, useMipmaps: true));
        SetSurfaceParameter("wave_texture", TextureFactory.Create(
            theme.WaveTexture, TextureSize, TextureSize, Image.Format.R8));
    }

    /// <summary>Sets the simulation time that animates water, flames and people.</summary>
    public void SetTickTime(double tickTime)
    {
        // All animations repeat after this time. Small values keep the precision in the shader
        float time = (float)(tickTime % (TerrainTheme.TextureSize * ModelTexture.FlameFrameCount * 5));
        SetSurfaceParameter("tick_time", time);
        foreach (ShaderMaterial material in _objectMaterials)
        {
            material.SetShaderParameter("tick_time", time);
        }
    }

    /// <summary>Sets the camera target, the world curvature and the distance of the horizon.</summary>
    public void SetCamera(Vector3 target, float curvature, float horizonDistance)
    {
        foreach (ShaderMaterial material in _surfaceMaterials.Concat(_objectMaterials))
        {
            material.SetShaderParameter("camera_target", target);
            material.SetShaderParameter("curvature", curvature);
            material.SetShaderParameter("horizon_distance", horizonDistance);
        }
    }

    private static ShaderMaterial CreateMaterial(string shaderName)
    {
        return new ShaderMaterial { Shader = GD.Load<Shader>($"res://shaders/{shaderName}.gdshader") };
    }

    private static void SetDrawDistance(ShaderMaterial material)
    {
        material.SetShaderParameter("draw_distance", DrawDistance.Maximum);
        material.SetShaderParameter("slope_behind_horizon", WorldCurvature.SlopeBehindHorizon);
        material.SetShaderParameter("sink_range", WorldCurvature.SinkRange);
        material.SetShaderParameter("sink_depth", WorldCurvature.SinkDepth);
    }

    private void SetSurfaceParameter(string name, Variant value)
    {
        foreach (ShaderMaterial material in _surfaceMaterials)
        {
            material.SetShaderParameter(name, value);
        }
    }
}
