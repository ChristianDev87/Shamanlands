using Godot;
using Shamanlands.Assets.Sprites;

namespace Shamanlands.Client.Rendering;

/// <summary>Packs sprites into the cells of a texture. The feet are at the same position in each cell.</summary>
internal sealed class SpriteAtlasBuilder
{
    /// <summary>Width and height of a cell in pixels.</summary>
    public const int CellSize = PersonAnimationParser.ImageSize;

    /// <summary>Cells per row of the texture.</summary>
    public const int Columns = 32;

    private const int BytesPerPixel = 4;
    private const int RowSize = CellSize * BytesPerPixel;

    private readonly SpriteLoader _loader;
    private readonly List<byte[]> _cells = new List<byte[]>();

    /// <summary>Initializes an empty atlas.</summary>
    public SpriteAtlasBuilder(SpriteLoader loader)
    {
        _loader = loader;
    }

    /// <summary>Adds the image of a person. Returns the index of its cell.</summary>
    public int AddPerson(Sprite sprite)
    {
        _cells.Add(_loader.ConvertToRgba(sprite));
        return _cells.Count - 1;
    }

    /// <summary>Adds a sprite that stands on the ground with its lower edge. Returns the index of its cell.</summary>
    public int AddStandingSprite(Sprite sprite)
    {
        byte[] pixels = _loader.ConvertToRgba(sprite);
        byte[] cell = new byte[CellSize * RowSize];
        int left = PersonAnimationParser.FootX - sprite.Width / 2;
        int top = PersonAnimationParser.FootY - sprite.Height;
        for (int row = 0; row < sprite.Height; row++)
        {
            Array.Copy(
                pixels,
                row * sprite.Width * BytesPerPixel,
                cell,
                (top + row) * RowSize + left * BytesPerPixel,
                sprite.Width * BytesPerPixel);
        }

        _cells.Add(cell);
        return _cells.Count - 1;
    }

    /// <summary>Creates the texture.</summary>
    public ImageTexture Build()
    {
        int rowCount = Math.Max((_cells.Count + Columns - 1) / Columns, 1);
        byte[] pixels = new byte[rowCount * Columns * CellSize * RowSize];
        for (int i = 0; i < _cells.Count; i++)
        {
            int start = (i / Columns * CellSize * Columns + i % Columns) * RowSize;
            for (int row = 0; row < CellSize; row++)
            {
                Array.Copy(_cells[i], row * RowSize, pixels, start + row * Columns * RowSize, RowSize);
            }
        }

        return TextureFactory.Create(pixels, Columns * CellSize, rowCount * CellSize, Image.Format.Rgba8);
    }
}
