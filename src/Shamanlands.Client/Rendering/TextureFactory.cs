using Godot;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates textures from raw or encoded image data.</summary>
internal static class TextureFactory
{
    /// <summary>Creates a texture from row-major pixel data.</summary>
    public static ImageTexture Create(
        byte[] pixels, int width, int height, Image.Format format, bool useMipmaps = false)
    {
        using Image image = Image.CreateFromData(width, height, useMipmaps: false, format, pixels);
        return CreateFromImage(image, useMipmaps);
    }

    /// <summary>Creates a texture with mipmaps from an encoded PNG file.</summary>
    public static ImageTexture CreateFromPng(byte[] data)
    {
        using Image image = new Image();
        image.LoadPngFromBuffer(data);
        return CreateFromImage(image, useMipmaps: true);
    }

    private static ImageTexture CreateFromImage(Image image, bool useMipmaps)
    {
        if (useMipmaps)
        {
            image.GenerateMipmaps();
        }

        return ImageTexture.CreateFromImage(image);
    }
}
