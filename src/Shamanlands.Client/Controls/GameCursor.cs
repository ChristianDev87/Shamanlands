using Godot;
using Shamanlands.Assets.Sprites;

namespace Shamanlands.Client.Controls;

/// <summary>Animated mouse cursor with the images of the original.</summary>
internal sealed class GameCursor
{
    private const int ArrowSprite = 14;

    // The images of actions are at the lower right of a small arrow that shows the exact position
    private const int ActionOffset = 10;

    private const int ReferenceScreenHeight = 480;

    private static readonly int[] SelectSprites = { 30, 31, 32, 33, 32, 31 };
    private static readonly int[] WalkSprites = { 80, 81, 82, 83 };

    // Images per second
    private const double SelectFrameRate = 10;
    private const double WalkFrameRate = 7;

    private readonly Dictionary<CursorShape, ImageTexture[]> _textures = new Dictionary<CursorShape, ImageTexture[]>();
    private CursorShape _shape;
    private double _time;
    private ImageTexture? _currentTexture;

    /// <summary>Loads the images. Their size depends on the height of the screen.</summary>
    public void Load(SpriteLoader loader, float screenHeight)
    {
        int scale = Math.Max((int)MathF.Round(screenHeight / ReferenceScreenHeight), 1);
        using Image arrow = CreateImage(loader, ArrowSprite);
        _textures.Clear();
        _textures.Add(CursorShape.Arrow, new ImageTexture[] { CreateTexture(arrow, scale) });
        _textures.Add(CursorShape.Select, LoadTextures(loader, SelectSprites, arrow: null, scale));
        _textures.Add(CursorShape.Walk, LoadTextures(loader, WalkSprites, arrow, scale));
        _currentTexture = null;
    }

    /// <summary>Returns to the cursor of the system.</summary>
    public void Clear()
    {
        _textures.Clear();
        _currentTexture = null;
        Input.SetCustomMouseCursor(null);
    }

    /// <summary>Changes the shape.</summary>
    public void SetShape(CursorShape shape)
    {
        if (shape != _shape)
        {
            _shape = shape;
            _time = 0;
        }
    }

    /// <summary>Continues the animation.</summary>
    public void Update(TimeSpan frameTime)
    {
        if (!_textures.TryGetValue(_shape, out ImageTexture[]? textures))
        {
            return;
        }

        _time += frameTime.TotalSeconds;
        ImageTexture texture = textures[(int)(_time * GetFrameRate(_shape)) % textures.Length];
        if (texture != _currentTexture)
        {
            _currentTexture = texture;
            Input.SetCustomMouseCursor(texture);
        }
    }

    private static double GetFrameRate(CursorShape shape)
    {
        if (shape == CursorShape.Walk)
        {
            return WalkFrameRate;
        }

        return SelectFrameRate;
    }

    private static ImageTexture[] LoadTextures(SpriteLoader loader, int[] sprites, Image? arrow, int scale)
    {
        ImageTexture[] textures = new ImageTexture[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        {
            using Image image = CreateImage(loader, sprites[i]);
            if (arrow is null)
            {
                textures[i] = CreateTexture(image, scale);
                continue;
            }

            using Image combinedImage = Combine(arrow, image);
            textures[i] = CreateTexture(combinedImage, scale);
        }

        return textures;
    }

    private static Image Combine(Image arrow, Image action)
    {
        int width = ActionOffset + action.GetWidth();
        int height = Math.Max(arrow.GetHeight(), action.GetHeight());
        Image image = Image.CreateEmpty(width, height, useMipmaps: false, Image.Format.Rgba8);
        image.BlitRect(action, new Rect2I(Vector2I.Zero, action.GetSize()), new Vector2I(ActionOffset, 0));
        image.BlendRect(arrow, new Rect2I(Vector2I.Zero, arrow.GetSize()), Vector2I.Zero);
        return image;
    }

    private static Image CreateImage(SpriteLoader loader, int index)
    {
        Sprite sprite = loader.LoadCursorSprite(index);
        return Image.CreateFromData(
            sprite.Width, sprite.Height, useMipmaps: false, Image.Format.Rgba8, loader.ConvertToRgba(sprite));
    }

    private static ImageTexture CreateTexture(Image image, int scale)
    {
        using Image scaledImage = (Image)image.Duplicate();
        scaledImage.Resize(image.GetWidth() * scale, image.GetHeight() * scale, Image.Interpolation.Nearest);
        return ImageTexture.CreateFromImage(scaledImage);
    }
}
