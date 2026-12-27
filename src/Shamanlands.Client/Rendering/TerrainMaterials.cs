using Godot;
using Shamanlands.Assets.Models;
using Shamanlands.Assets.Themes;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Terrain;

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

    /// <summary>Uploads the terrain data of a map.</summary>
    public void SetMap(GameMap map)
    {
        _objectMaterials.Clear();

        Heightmap heightmap = map.Heightmap;
        int size = heightmap.Grid.Size;
        TerrainShading shading = new TerrainShading(heightmap, map.Objects);
        float[] heights = new float[heightmap.Grid.CellCount];
        byte[] landCells = new byte[heights.Length];
        byte[] shadingMap = new byte[heights.Length * 2];
        for (int i = 0; i < heights.Length; i++)
        {
            Cell corner = new Cell(i % size, i / size);
            int height = heightmap.GetHeight(corner);
            heights[i] = (float)Math.Max(height, 0) / Heightmap.UnitsPerCell;
            if (HasLand(heightmap, corner))
            {
                landCells[i] = byte.MaxValue;
            }

            shadingMap[i * 2] = (byte)shading.GetShade(corner);
            shadingMap[i * 2 + 1] = (byte)shading.GetSlope(corner);
        }

        byte[] heightPixels = new byte[heights.Length * sizeof(float)];
        Buffer.BlockCopy(heights, 0, heightPixels, 0, heightPixels.Length);
        SetSurfaceParameter("map_size", (float)size);
        SetSurfaceParameter("height_map", TextureFactory.Create(heightPixels, size, size, Image.Format.Rf));
        SetSurfaceParameter("land_cells", TextureFactory.Create(landCells, size, size, Image.Format.R8));
        SetSurfaceParameter("shading_map", TextureFactory.Create(shadingMap, size, size, Image.Format.Rg8));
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

    /// <summary>Returns whether at least one corner of the cell is above the sea.</summary>
    private static bool HasLand(Heightmap heightmap, Cell cell)
    {
        return heightmap.GetHeight(cell) > 0
            || heightmap.GetHeight(cell + new Cell(1, 0)) > 0
            || heightmap.GetHeight(cell + new Cell(0, 1)) > 0
            || heightmap.GetHeight(cell + new Cell(1, 1)) > 0;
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
