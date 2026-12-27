namespace Shamanlands.Assets.Sprites;

/// <summary>An image with palette indices in row-major order.</summary>
public sealed class Sprite
{
    /// <summary>Initializes a transparent sprite.</summary>
    public Sprite(int width, int height)
    {
        Width = width;
        Height = height;
        Pixels = new byte[width * height];
        PixelKinds = new PixelKind[width * height];
    }

    /// <summary>Gets the width in pixels.</summary>
    public int Width { get; }

    /// <summary>Gets the height in pixels.</summary>
    public int Height { get; }

    /// <summary>Gets the palette indices.</summary>
    public byte[] Pixels { get; }

    /// <summary>Gets how each pixel is drawn. Index 0 is a normal color, so it does not mean transparent.</summary>
    public PixelKind[] PixelKinds { get; }
}
