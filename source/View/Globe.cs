using Godot;
using Shamanlands.Core;

namespace Shamanlands.View;

/// <summary>The whole world as a globe, behind the last level of the camera.</summary>
internal sealed class Globe
{
    private readonly ShaderMaterial _material = new() { Shader = GD.Load<Shader>("res://shaders/globe.gdshader") };
    private readonly ColorRect _picture;

    /// <summary>Puts itself into the window, still out of sight.</summary>
    public Globe(Window window)
    {
        _picture = new ColorRect
        {
            Material = _material,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Visible = false,
        };
        window.AddChild(_picture);
        _picture.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }

    /// <summary>Shows this ground from now on.</summary>
    public void Show(Terrain terrain)
    {
        int size = terrain.Grid.Size;
        float[] heights = new float[terrain.Grid.CellCount];
        for (int i = 0; i < heights.Length; i++)
        {
            heights[i] = GroundMesh.GroundInView(terrain.Heights[i]);
        }

        byte[] bytes = new byte[heights.Length * sizeof(float)];
        Buffer.BlockCopy(heights, 0, bytes, 0, bytes.Length);
        using var image = Image.CreateFromData(size, size, false, Image.Format.Rf, bytes);
        // Not every graphics card blends between pixels with whole floating point numbers
        image.Convert(Image.Format.Rh);
        _material.SetShaderParameter("heights", ImageTexture.CreateFromImage(image));
        _material.SetShaderParameter("map_size", (float)size);
    }

    /// <summary>
    /// Turns this spot of the map to the front. <paramref name="share"/> goes from 0, nothing to see, to 1, the whole
    /// globe.
    /// </summary>
    public void TurnTo(Vector3 middle, float share)
    {
        _picture.Visible = share > 0;
        if (_picture.Visible)
        {
            _material.SetShaderParameter("middle", new Vector2(middle.X, middle.Z));
            _material.SetShaderParameter("screen", _picture.Size);
            _material.SetShaderParameter("share", share);
        }
    }
}
