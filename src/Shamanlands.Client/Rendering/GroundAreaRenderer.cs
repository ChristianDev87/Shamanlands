using Godot;
using Shamanlands.Client.Controls;

namespace Shamanlands.Client.Rendering;

/// <summary>Shows a highlighted area on the ground.</summary>
internal sealed class GroundAreaRenderer
{
    private readonly ShaderMaterial _material;

    /// <summary>Initializes the renderer without an area.</summary>
    public GroundAreaRenderer(TerrainMaterials materials)
    {
        _material = materials.Terrain;
    }

    /// <summary>Shows an area.</summary>
    public void Show(GroundArea area)
    {
        _material.SetShaderParameter("area_start", area.Start);
        _material.SetShaderParameter("area_right", area.Right);
        _material.SetShaderParameter("area_size", area.Size);
    }

    /// <summary>Hides the area.</summary>
    public void Hide()
    {
        _material.SetShaderParameter("area_size", Vector2.Zero);
    }
}
