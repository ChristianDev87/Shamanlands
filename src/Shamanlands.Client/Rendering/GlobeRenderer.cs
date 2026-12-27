using Godot;
using Shamanlands.Client.Cameras;

namespace Shamanlands.Client.Rendering;

/// <summary>Displays the map as a globe on the farthest zoom level.</summary>
internal sealed class GlobeRenderer
{
    private readonly ShaderMaterial _material;
    private readonly ColorRect _screen;

    /// <summary>Adds the globe view to the window. It is hidden initially.</summary>
    public GlobeRenderer(Window window, TerrainMaterials materials)
    {
        _material = materials.Globe;
        _material.SetShaderParameter("globe_radius", GlobeProjection.Radius);
        _screen = new ColorRect
        {
            Material = _material,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Visible = false,
        };
        window.AddChild(_screen);
        _screen.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }

    /// <summary>Sets the transition from the map view (0) to the globe view (1).</summary>
    public void SetTransition(float transition)
    {
        _screen.Visible = transition > 0;
        if (_screen.Visible)
        {
            _material.SetShaderParameter("screen_size", _screen.Size);
            _material.SetShaderParameter("transition", transition);
        }
    }
}
