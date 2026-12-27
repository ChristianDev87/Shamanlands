using Shamanlands.Assets.Themes;

namespace Shamanlands.Assets.Sprites;

/// <summary>Loads the images of lights, smoke and dust. All pixels have premultiplied alpha.</summary>
public sealed class EffectSpriteLoader
{
    private const int BytesPerPixel = 4;

    // Higher color indices are not blended with the background
    private const int FirstOpaqueColor = 128;

    // The dust images contain densities. The color was read from the running original
    private const int EmptyDust = 31;
    private const int DustOpacityPerStep = 14;
    private const int MaxDustOpacity = 200;
    private static readonly byte[] DustColor = { 155, 117, 85 };

    private readonly AssetFile _sprites;
    private readonly Palette _palette;
    private readonly BlendTable _blendTable;

    /// <summary>Initializes the loader for the colors of a terrain theme.</summary>
    /// <exception cref="AssetException">A file is missing or invalid.</exception>
    public EffectSpriteLoader(GameInstallation installation, int themeIndex)
    {
        char theme = ThemeId.FromIndex(themeIndex);
        _sprites = installation.ReadFile("data/hfx0-0.dat");
        _palette = new Palette(installation.ReadFile($"data/pal0-{theme}.dat"));
        _blendTable = new BlendTable(installation.ReadFile($"data/al0-{theme}.dat"), _palette);
    }

    /// <summary>Loads an image of light or smoke.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public EffectImage LoadLight(int index)
    {
        Sprite sprite = SpriteParser.Parse(_sprites, index);
        byte[] pixels = new byte[sprite.Pixels.Length * BytesPerPixel];
        for (int i = 0; i < sprite.Pixels.Length; i++)
        {
            int color = sprite.Pixels[i];
            Span<byte> pixel = pixels.AsSpan(i * BytesPerPixel, BytesPerPixel);
            if (color >= FirstOpaqueColor)
            {
                _palette.GetColor(color).CopyTo(pixel);
                pixel[^1] = byte.MaxValue;
            }
            else if (color != 0)
            {
                _blendTable.WriteColor(color, pixel);
            }
        }

        return new EffectImage(sprite.Width, sprite.Height, pixels);
    }

    /// <summary>Loads an image of dust.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public EffectImage LoadDust(int index)
    {
        Sprite sprite = SpriteParser.Parse(_sprites, index);
        byte[] pixels = new byte[sprite.Pixels.Length * BytesPerPixel];
        for (int i = 0; i < sprite.Pixels.Length; i++)
        {
            int density = Math.Max(sprite.Pixels[i] - EmptyDust, 0);
            int opacity = Math.Min(density * DustOpacityPerStep, MaxDustOpacity);
            for (int channel = 0; channel < DustColor.Length; channel++)
            {
                pixels[i * BytesPerPixel + channel] = (byte)(DustColor[channel] * opacity / byte.MaxValue);
            }

            pixels[i * BytesPerPixel + DustColor.Length] = (byte)opacity;
        }

        return new EffectImage(sprite.Width, sprite.Height, pixels);
    }
}
