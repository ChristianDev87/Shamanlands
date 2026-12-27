using Godot;
using Shamanlands.Assets.Sprites;

namespace Shamanlands.Client.Rendering;

/// <summary>The images of all effects in one texture.</summary>
internal sealed class EffectAtlas
{
    /// <summary>First image of the twinkling star.</summary>
    public const int Star = 0;

    /// <summary>First image of the white cloud.</summary>
    public const int Cloud = Star + StarCount;

    /// <summary>First image of the golden spark.</summary>
    public const int Spark = Cloud + CloudCount;

    /// <summary>First image of the dust.</summary>
    public const int Dust = Spark + SparkCount;

    /// <summary>Number of images of the star.</summary>
    public const int StarCount = 16;

    /// <summary>Number of images of the cloud.</summary>
    public const int CloudCount = 8;

    /// <summary>Number of images of the spark.</summary>
    public const int SparkCount = 8;

    /// <summary>Number of images of the dust.</summary>
    public const int DustCount = 20;

    /// <summary>Width and height of a cell in pixels.</summary>
    public const int CellSize = 144;

    /// <summary>Cells per row.</summary>
    public const int Columns = 8;

    // The bright core of the star is this far below the center of its image
    private const int StarCoreOffset = 18;

    // Numbers of the sprites in the original
    private const int StarSprite = 1288;
    private const int CloudSprite = 314;
    private const int SparkSprite = 322;
    private const int DustSprite = 1160;

    private const int BytesPerPixel = 4;

    private readonly List<EffectImage> _images = new List<EffectImage>();

    /// <summary>Loads all images.</summary>
    public EffectAtlas(EffectSpriteLoader loader)
    {
        AddLights(loader, StarSprite, StarCount);
        AddLights(loader, CloudSprite, CloudCount);
        AddLights(loader, SparkSprite, SparkCount);
        for (int i = 0; i < DustCount; i++)
        {
            _images.Add(loader.LoadDust(DustSprite + i));
        }
    }

    /// <summary>Creates the texture.</summary>
    public ImageTexture CreateTexture()
    {
        int rowCount = (_images.Count + Columns - 1) / Columns;
        int stride = Columns * CellSize * BytesPerPixel;
        byte[] pixels = new byte[rowCount * CellSize * stride];
        for (int i = 0; i < _images.Count; i++)
        {
            EffectImage image = _images[i];
            int left = i % Columns * CellSize + (CellSize - image.Width) / 2;
            int top = i / Columns * CellSize + (CellSize - image.Height) / 2;
            if (i < Star + StarCount)
            {
                top -= StarCoreOffset;
            }

            int rowSize = image.Width * BytesPerPixel;
            for (int row = 0; row < image.Height; row++)
            {
                Array.Copy(image.Pixels, row * rowSize, pixels, (top + row) * stride + left * BytesPerPixel, rowSize);
            }
        }

        return TextureFactory.Create(pixels, Columns * CellSize, rowCount * CellSize, Image.Format.Rgba8);
    }

    private void AddLights(EffectSpriteLoader loader, int firstSprite, int count)
    {
        for (int i = 0; i < count; i++)
        {
            _images.Add(loader.LoadLight(firstSprite + i));
        }
    }
}
