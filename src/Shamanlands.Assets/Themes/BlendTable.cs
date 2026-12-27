namespace Shamanlands.Assets.Themes;

/// <summary>
/// Table that the original uses to draw transparent colors. It contains the resulting color index for each image color
/// and each background color.
/// </summary>
internal sealed class BlendTable
{
    private const int ColorCount = 256;

    private readonly byte[] _table;
    private readonly Palette _palette;
    private readonly int _black;
    private readonly int _white;

    /// <summary>Initializes the table from a file.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public BlendTable(AssetFile file, Palette palette)
    {
        if (file.Data.Length != ColorCount * ColorCount)
        {
            throw new AssetException(file.Name, "The file has the wrong size.");
        }

        _table = file.Data;
        _palette = palette;
        _black = 1;
        _white = 1;
        for (int i = 2; i < ColorCount; i++)
        {
            if (GetBrightness(i) < GetBrightness(_black))
            {
                _black = i;
            }

            if (GetBrightness(i) > GetBrightness(_white))
            {
                _white = i;
            }
        }
    }

    /// <summary>
    /// Returns a color as RGBA, premultiplied by its opacity. The opacity is the difference between the results on a
    /// black and on a white background.
    /// </summary>
    public byte[] GetOverlayColor(int index)
    {
        ReadOnlySpan<byte> onBlack = _palette.GetColor(_table[index * ColorCount + _black]);
        ReadOnlySpan<byte> onWhite = _palette.GetColor(_table[index * ColorCount + _white]);
        int difference = 0;
        for (int i = 0; i < onBlack.Length; i++)
        {
            difference += Math.Max(onWhite[i] - onBlack[i], 0);
        }

        int opacity = byte.MaxValue - difference / onBlack.Length;
        return new byte[] { onBlack[0], onBlack[1], onBlack[2], (byte)opacity };
    }

    private int GetBrightness(int index)
    {
        ReadOnlySpan<byte> color = _palette.GetColor(index);
        return color[0] + color[1] + color[2];
    }
}
