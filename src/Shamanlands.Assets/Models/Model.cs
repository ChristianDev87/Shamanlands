namespace Shamanlands.Assets.Models;

/// <summary>A 3D model of the original.</summary>
public sealed class Model
{
    /// <summary>Initializes the model.</summary>
    public Model(ModelSurface opaque, ModelSurface cutout, ModelSurface flames)
    {
        Opaque = opaque;
        Cutout = cutout;
        Flames = flames;
    }

    /// <summary>Gets the faces without holes. Transparent pixels of the texture are drawn in their color.</summary>
    public ModelSurface Opaque { get; }

    /// <summary>Gets the faces with holes at the transparent pixels of the texture.</summary>
    public ModelSurface Cutout { get; }

    /// <summary>Gets the faces with animated flames. Each face shows a whole frame of the animation.</summary>
    public ModelSurface Flames { get; }
}
