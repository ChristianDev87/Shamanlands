namespace Shamanlands.Assets.Themes;

/// <summary>Color palette with 256 entries.</summary>
internal sealed class Palette
{
    private const int ColorCount = 256;
    private const int BytesPerEntry = 4;
    private const int BytesPerPixel = 3;

    private readonly byte[] _entries;

    /// <summary>Initializes the palette from a palette file.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public Palette(AssetFile file)
    {
        if (file.Data.Length < ColorCount * BytesPerEntry)
        {
            throw new AssetException(file.Name, "The file is too short.");
        }

        _entries = file.Data;
    }

    /// <summary>Gets the RGB color of an entry.</summary>
    public ReadOnlySpan<byte> GetColor(int index)
    {
        return _entries.AsSpan(index * BytesPerEntry, BytesPerPixel);
    }

    /// <summary>Converts color indices to RGB pixels.</summary>
    public byte[] ConvertToRgb(ReadOnlySpan<byte> indices)
    {
        byte[] pixels = new byte[indices.Length * BytesPerPixel];
        for (int i = 0; i < indices.Length; i++)
        {
            GetColor(indices[i]).CopyTo(pixels.AsSpan(i * BytesPerPixel));
        }

        return pixels;
    }
}
