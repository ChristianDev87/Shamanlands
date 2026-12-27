namespace Shamanlands.Assets.Themes;

/// <summary>Sky textures of a terrain theme as encoded PNG files.</summary>
public sealed class SkyTextures
{
    /// <summary>Initializes the sky textures.</summary>
    public SkyTextures(byte[] gradient, byte[] lowerClouds, byte[] upperClouds)
    {
        Gradient = gradient;
        LowerClouds = lowerClouds;
        UpperClouds = upperClouds;
    }

    /// <summary>Gets the background gradient.</summary>
    public byte[] Gradient { get; }

    /// <summary>Gets the cloud layer in the background.</summary>
    public byte[] LowerClouds { get; }

    /// <summary>Gets the cloud layer in the foreground.</summary>
    public byte[] UpperClouds { get; }
}
