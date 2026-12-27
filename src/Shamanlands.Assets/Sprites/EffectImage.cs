namespace Shamanlands.Assets.Sprites;

/// <summary>An image with row-major RGBA pixels and premultiplied alpha.</summary>
public sealed class EffectImage
{
    /// <summary>Initializes the image.</summary>
    public EffectImage(int width, int height, byte[] pixels)
    {
        Width = width;
        Height = height;
        Pixels = pixels;
    }

    /// <summary>Gets the width in pixels.</summary>
    public int Width { get; }

    /// <summary>Gets the height in pixels.</summary>
    public int Height { get; }

    /// <summary>Gets the pixels.</summary>
    public byte[] Pixels { get; }
}
