using Shamanlands.Assets.Themes;

namespace Shamanlands.Assets.Sprites;

/// <summary>
/// The table with which the original blends lights and smoke with the background: it contains the resulting color index
/// for each combination of image and background color.
/// </summary>
internal sealed class BlendTable
{
    private const int ColorCount = 256;

    // Index 0 is not used as a color in effect images
    private const int FirstColor = 1;

    private readonly byte[] _table;
    private readonly Palette _palette;
    private readonly int _darkestColor;
    private readonly int _brightestColor;

    /// <summary>Initializes the table from a blend table file.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public BlendTable(AssetFile file, Palette palette)
    {
        if (file.Data.Length != ColorCount * ColorCount)
        {
            throw new AssetException(file.Name, "The file has the wrong size.");
        }

        _table = file.Data;
        _palette = palette;
        _darkestColor = FirstColor;
        _brightestColor = FirstColor;
        for (int i = FirstColor; i < ColorCount; i++)
        {
            if (GetBrightness(i) < GetBrightness(_darkestColor))
            {
                _darkestColor = i;
            }

            if (GetBrightness(i) > GetBrightness(_brightestColor))
            {
                _brightestColor = i;
            }
        }
    }

    /// <summary>
    /// Writes the RGBA color with premultiplied alpha that has nearly the same effect as the table. It follows from the
    /// results on a dark and on a bright background.
    /// </summary>
    public void WriteColor(int colorIndex, Span<byte> pixel)
    {
        ReadOnlySpan<byte> onDark = _palette.GetColor(_table[colorIndex * ColorCount + _darkestColor]);
        ReadOnlySpan<byte> onBright = _palette.GetColor(_table[colorIndex * ColorCount + _brightestColor]);
        int difference = 0;
        int brightestChannel = 0;
        for (int i = 0; i < onDark.Length; i++)
        {
            pixel[i] = onDark[i];
            difference += Math.Max(onBright[i] - onDark[i], 0);
            brightestChannel = Math.Max(brightestChannel, onDark[i]);
        }

        // Lights never darken the background. The table does in a few entries because the palette is limited
        pixel[onDark.Length] = (byte)Math.Min(byte.MaxValue - difference / onDark.Length, brightestChannel);
    }

    private int GetBrightness(int colorIndex)
    {
        ReadOnlySpan<byte> color = _palette.GetColor(colorIndex);
        return color[0] + color[1] + color[2];
    }
}
