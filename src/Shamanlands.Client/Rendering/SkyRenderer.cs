using Godot;
using Shamanlands.Assets.Themes;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the scene nodes of sky and lighting.</summary>
internal sealed class SkyRenderer
{
    private static readonly Color FallbackColor = new Color(0.38f, 0.54f, 0.69f);

    private readonly ShaderMaterial _material;
    private readonly Godot.Environment _environment;

    /// <summary>Adds sky and lighting to the window.</summary>
    public SkyRenderer(Window window)
    {
        _material = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/sky.gdshader") };
        _environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = FallbackColor,
            Sky = new Sky { SkyMaterial = _material },
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = Colors.White,
            AmbientLightEnergy = 0.55f,
        };
        window.AddChild(new WorldEnvironment { Environment = _environment });

        // Lights the objects on the map. Terrain and sea are unshaded
        window.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-48, -50, 0) });
    }

    /// <summary>Sets the sky textures. Without textures the sky has a single color.</summary>
    public void SetTextures(SkyTextures? textures)
    {
        if (textures is null)
        {
            _environment.BackgroundMode = Godot.Environment.BGMode.Color;
            return;
        }

        _material.SetShaderParameter("gradient_texture", TextureFactory.CreateFromPng(textures.Gradient));
        _material.SetShaderParameter("lower_clouds_texture", CreateCloudTexture(textures.LowerClouds));
        _material.SetShaderParameter("upper_clouds_texture", CreateCloudTexture(textures.UpperClouds));
        _environment.BackgroundMode = Godot.Environment.BGMode.Sky;
    }

    /// <summary>Aligns the sky with the screen.</summary>
    /// <param name="aspectRatio">Width of the screen divided by its height.</param>
    /// <param name="horizonPosition">Vertical screen position of the horizon from 0 (top) to 1 (bottom).</param>
    public void SetView(float aspectRatio, float horizonPosition)
    {
        _material.SetShaderParameter("aspect_ratio", aspectRatio);
        _material.SetShaderParameter("horizon_position", horizonPosition);
    }

    /// <summary>Sets the position of the clouds.</summary>
    public void SetClouds(CloudMotion clouds)
    {
        _material.SetShaderParameter("cloud_rotation", clouds.Rotation);
        _material.SetShaderParameter("cloud_offset", clouds.Offset);
    }

    /// <summary>
    /// Creates a texture that repeats without a line. The last row of some cloud images is damaged, so it is replaced
    /// by the average of its neighbors.
    /// </summary>
    private static ImageTexture CreateCloudTexture(byte[] png)
    {
        using Image image = new Image();
        image.LoadPngFromBuffer(png);
        int lastRow = image.GetHeight() - 1;
        for (int x = 0; x < image.GetWidth(); x++)
        {
            Color average = image.GetPixel(x, lastRow - 1).Lerp(image.GetPixel(x, 0), 0.5f);
            image.SetPixel(x, lastRow, average);
        }

        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }
}
