namespace Shamanlands.Assets.Themes;

/// <summary>Color tables and textures of a terrain theme. All images are stored in row-major order.</summary>
public sealed class TerrainTheme
{
    /// <summary>Initializes the terrain theme.</summary>
    public TerrainTheme(
        byte[] colorIndices,
        byte[] colors,
        byte[] cliffColors,
        byte[] detailTexture,
        byte[] waveTexture,
        SkyTextures? sky)
    {
        ColorIndices = colorIndices;
        Colors = colors;
        CliffColors = cliffColors;
        DetailTexture = detailTexture;
        WaveTexture = waveTexture;
        Sky = sky;
    }

    /// <summary>Gets the color index by shade (x) and height (y).</summary>
    public byte[] ColorIndices { get; }

    /// <summary>Gets the color table as RGB. The rows below <see cref="SeaLevelRow"/> contain the sea colors.</summary>
    public byte[] Colors { get; }

    /// <summary>Gets the RGB color by color index (x) and slope (y).</summary>
    public byte[] CliffColors { get; }

    /// <summary>Gets the tileable detail texture, 128 is neutral.</summary>
    public byte[] DetailTexture { get; }

    /// <summary>Gets the tileable height field of the waves.</summary>
    public byte[] WaveTexture { get; }

    /// <summary>Gets the sky textures, or <see langword="null"/> if the theme has none.</summary>
    public SkyTextures? Sky { get; }

    /// <summary>Number of themes.</summary>
    public const int Count = 36;

    /// <summary>Width of the color table.</summary>
    public const int ShadeCount = 256;

    /// <summary>Height of the color table.</summary>
    public const int HeightCount = 1152;

    /// <summary>Row of the color table that corresponds to sea level.</summary>
    public const int SeaLevelRow = 128;

    /// <summary>Width of the cliff color table.</summary>
    public const int CliffColorCount = 128;

    /// <summary>Height of the cliff color table.</summary>
    public const int SlopeCount = 64;

    /// <summary>Width and height of the detail and wave textures.</summary>
    public const int TextureSize = 256;
}
