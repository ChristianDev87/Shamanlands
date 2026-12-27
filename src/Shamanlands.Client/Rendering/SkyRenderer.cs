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
        _material.SetShaderParameter("lower_clouds_texture", TextureFactory.CreateFromPng(textures.LowerClouds));
        _material.SetShaderParameter("upper_clouds_texture", TextureFactory.CreateFromPng(textures.UpperClouds));
        _environment.BackgroundMode = Godot.Environment.BGMode.Sky;
    }

    /// <summary>Aligns the sky with the camera.</summary>
    /// <param name="aspectRatio">Width of the screen divided by its height.</param>
    /// <param name="horizonPosition">Vertical screen position of the horizon from 0 (top) to 1 (bottom).</param>
    /// <param name="heading">Clockwise camera rotation in turns.</param>
    /// <param name="travel">Camera movement to the right (x) and forward (y) in cells.</param>
    public void SetView(float aspectRatio, float horizonPosition, float heading, Vector2 travel)
    {
        _material.SetShaderParameter("aspect_ratio", aspectRatio);
        _material.SetShaderParameter("horizon_position", horizonPosition);
        _material.SetShaderParameter("heading", heading);
        _material.SetShaderParameter("travel", travel);
    }
}
