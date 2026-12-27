using System.Buffers.Binary;
using System.Text;

namespace Shamanlands.Assets.Sprites;

/// <summary>Parses single sprites of a sprite archive (PSFB).</summary>
public static class SpriteParser
{
    private const int HeaderSize = 8;
    private const int CountOffset = 4;
    private const int EntrySize = 8;

    // Offsets within an entry
    private const int WidthOffset = 0;
    private const int HeightOffset = 2;
    private const int DataOffset = 4;

    private static readonly byte[] Signature = Encoding.ASCII.GetBytes("PSFB");

    /// <summary>Parses a sprite by its zero-based index.</summary>
    /// <exception cref="AssetException">The file is invalid or does not contain the sprite.</exception>
    public static Sprite Parse(AssetFile file, int index)
    {
        ReadOnlySpan<byte> data = file.Data;
        if (data.Length < HeaderSize || !data.StartsWith(Signature))
        {
            throw new AssetException(file.Name, "The file is not a sprite archive.");
        }

        int count = BinaryPrimitives.ReadUInt16LittleEndian(data[CountOffset..]);
        if (index < 0 || index >= count || HeaderSize + count * EntrySize > data.Length)
        {
            throw new AssetException(file.Name, $"Sprite {index} does not exist.");
        }

        ReadOnlySpan<byte> entry = data.Slice(HeaderSize + index * EntrySize, EntrySize);
        int width = BinaryPrimitives.ReadUInt16LittleEndian(entry[WidthOffset..]);
        int height = BinaryPrimitives.ReadUInt16LittleEndian(entry[HeightOffset..]);
        long start = BinaryPrimitives.ReadUInt32LittleEndian(entry[DataOffset..]);
        if (start > data.Length)
        {
            throw new AssetException(file.Name, $"Sprite {index} is incomplete.");
        }

        Sprite sprite = new Sprite(width, height);
        if (!TryDecode(data[(int)start..], sprite))
        {
            throw new AssetException(file.Name, $"Sprite {index} is incomplete.");
        }

        return sprite;
    }

    /// <summary>
    /// Decodes the rows. Each row consists of runs: a positive count is followed by pixels, a negative count skips
    /// transparent pixels and zero ends the row.
    /// </summary>
    private static bool TryDecode(ReadOnlySpan<byte> data, Sprite sprite)
    {
        int position = 0;
        for (int row = 0; row < sprite.Height; row++)
        {
            int x = 0;
            while (true)
            {
                if (position >= data.Length)
                {
                    return false;
                }

                int count = (sbyte)data[position];
                position++;
                if (count == 0)
                {
                    break;
                }

                if (count < 0)
                {
                    x -= count;
                    continue;
                }

                if (x + count > sprite.Width || position + count > data.Length)
                {
                    return false;
                }

                int start = row * sprite.Width + x;
                data.Slice(position, count).CopyTo(sprite.Pixels.AsSpan(start));
                sprite.PixelKinds.AsSpan(start, count).Fill(PixelKind.Opaque);
                position += count;
                x += count;
            }
        }

        return true;
    }
}
