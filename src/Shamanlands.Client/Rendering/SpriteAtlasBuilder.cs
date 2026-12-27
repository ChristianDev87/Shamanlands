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
    private readonly List<byte> _sizes = new List<byte>();

    /// <summary>Initializes an empty atlas.</summary>
    public SpriteAtlasBuilder(SpriteLoader loader)
    {
        _loader = loader;
    }

    private int RowCount
    {
        get
        {
            return Math.Max((_cells.Count + Columns - 1) / Columns, 1);
        }
    }

    /// <summary>Adds the image of a person. Returns the index of its cell.</summary>
    public int AddPerson(AnimationFrame frame)
    {
        _cells.Add(_loader.ConvertToRgba(frame.Image));
        AddSize(frame.Width, frame.Height);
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
        AddSize(sprite.Width, sprite.Height);
        return _cells.Count - 1;
    }

    /// <summary>Creates a texture with one pixel per cell that contains the width (r) and height (g) of its image.</summary>
    public ImageTexture BuildSizes()
    {
        byte[] pixels = new byte[RowCount * Columns * 2];
        _sizes.CopyTo(pixels);
        return TextureFactory.Create(pixels, Columns, RowCount, Image.Format.Rg8);
    }

    /// <summary>Creates the texture.</summary>
    public ImageTexture Build()
    {
        int rowCount = RowCount;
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

    private void AddSize(int width, int height)
    {
        _sizes.Add((byte)width);
        _sizes.Add((byte)height);
    }
}
