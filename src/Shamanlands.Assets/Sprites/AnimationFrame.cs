namespace Shamanlands.Assets.Sprites;

/// <summary>One image of an animated person.</summary>
public sealed class AnimationFrame
{
    /// <summary>Initializes the frame.</summary>
    public AnimationFrame(Sprite image, int width, int height)
    {
        Image = image;
        Width = width;
        Height = height;
    }

    /// <summary>Gets the image.</summary>
    public Sprite Image { get; }

    /// <summary>Gets the width of the person in pixels, as stored in the original.</summary>
    public int Width { get; }

    /// <summary>Gets the height of the person above the feet in pixels, as stored in the original.</summary>
    public int Height { get; }
}
