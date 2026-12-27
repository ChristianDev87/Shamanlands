using Shamanlands.Assets.Themes;

namespace Shamanlands.Assets.Sprites;

/// <summary>Loads the sprites of people and plants from the original game.</summary>
public sealed class SpriteLoader
{
    /// <summary>Alpha value of shadow pixels in converted sprites.</summary>
    public const byte ShadowAlpha = 128;

    private const int BytesPerPixel = 4;

    private readonly AnimationBank _animationBank;
    private readonly AssetFile _effectSprites;
    private readonly AssetFile _cursorSprites;
    private readonly Palette _palette;

    /// <summary>Initializes the loader for the colors of a terrain theme.</summary>
    /// <exception cref="AssetException">A file is missing or invalid.</exception>
    public SpriteLoader(GameInstallation installation, int themeIndex)
    {
        _animationBank = new AnimationBank(
            sprites: installation.ReadFile("data/hspr0-0.dat"),
            animations: installation.ReadFile("data/vstart-0.ani"),
            frames: installation.ReadFile("data/vfra-0.ani"),
            elements: installation.ReadFile("data/vele-0.ani"));
        _effectSprites = installation.ReadFile("data/hfx0-0.dat");
        _cursorSprites = installation.ReadFile("data/point0-0.dat");
        _palette = new Palette(installation.ReadFile($"data/pal0-{ThemeId.FromIndex(themeIndex)}.dat"));
    }

    /// <summary>Loads the images of a person in one direction.</summary>
    /// <exception cref="AssetException">A file is invalid.</exception>
    public IReadOnlyList<AnimationFrame> LoadAnimation(int animation, int direction, PersonEquipment equipment, int tribe)
    {
        return PersonAnimationParser.Parse(_animationBank, animation, direction, equipment, tribe);
    }

    /// <summary>Loads a sprite that does not belong to a person, for example a plant.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public Sprite LoadEffectSprite(int index)
    {
        return SpriteParser.Parse(_effectSprites, index);
    }

    /// <summary>Loads an image of the mouse cursor.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public Sprite LoadCursorSprite(int index)
    {
        return SpriteParser.Parse(_cursorSprites, index);
    }

    /// <summary>Converts a sprite to RGBA pixels. Shadows are black with <see cref="ShadowAlpha"/>.</summary>
    public byte[] ConvertToRgba(Sprite sprite)
    {
        byte[] pixels = new byte[sprite.Pixels.Length * BytesPerPixel];
        for (int i = 0; i < sprite.Pixels.Length; i++)
        {
            if (sprite.PixelKinds[i] == PixelKind.Shadow)
            {
                pixels[i * BytesPerPixel + 3] = ShadowAlpha;
            }
            else if (sprite.PixelKinds[i] == PixelKind.Opaque)
            {
                _palette.GetColor(sprite.Pixels[i]).CopyTo(pixels.AsSpan(i * BytesPerPixel));
                pixels[i * BytesPerPixel + 3] = byte.MaxValue;
            }
        }

        return pixels;
    }
}
