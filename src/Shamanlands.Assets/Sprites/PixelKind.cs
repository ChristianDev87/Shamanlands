namespace Shamanlands.Assets.Sprites;

/// <summary>Describes how a pixel of a sprite is drawn.</summary>
public enum PixelKind
{
    /// <summary>The pixel is not drawn.</summary>
    Transparent,

    /// <summary>The pixel darkens the background.</summary>
    Shadow,

    /// <summary>The pixel has the color of its palette index.</summary>
    Opaque,
}
