namespace Shamanlands.Assets.Models;

/// <summary>Textures of the models in the colors of a terrain theme. All images are RGBA in row-major order.</summary>
public sealed class ModelTexture
{
    /// <summary>Initializes the model texture.</summary>
    public ModelTexture(byte[] tiles, byte[] flames)
    {
        Tiles = tiles;
        Flames = flames;
    }

    /// <summary>Gets the texture atlas of the models.</summary>
    public byte[] Tiles { get; }

    /// <summary>Gets the frames of the flames side by side. The colors are premultiplied by the opacity.</summary>
    public byte[] Flames { get; }

    /// <summary>Width and height of a tile.</summary>
    public const int TileSize = 32;

    /// <summary>Tiles per row of the texture atlas.</summary>
    public const int TilesPerRow = 8;

    /// <summary>Rows of the texture atlas.</summary>
    public const int RowCount = 32;

    /// <summary>Number of frames of the flame animation.</summary>
    public const int FlameFrameCount = 9;
}
