using Shamanlands.Assets.Themes;

namespace Shamanlands.Assets.Models;

/// <summary>Loads the model textures from the original game.</summary>
public sealed class ModelTextureLoader
{
    private const int TileSize = ModelTexture.TileSize;
    private const int Width = ModelTexture.TilesPerRow * TileSize;
    private const int Height = ModelTexture.RowCount * TileSize;
    private const int BytesPerPixel = 4;

    // Tiles with fire are drawn on a background of a single color that is not visible in the original
    private const int FirstFireTile = 72;
    private const int LastFireTile = 108;

    // Order of the flame tiles in data/ANIBL0-0.DAT
    private static readonly int[] FlameTiles = { 92, 93, 94, 95, 100, 101, 102, 103, 108 };

    private readonly GameInstallation _installation;

    /// <summary>Initializes the loader.</summary>
    public ModelTextureLoader(GameInstallation installation)
    {
        _installation = installation;
    }

    /// <summary>Loads the model textures of a terrain theme.</summary>
    /// <exception cref="AssetException">A file is missing or invalid.</exception>
    public ModelTexture Load(int themeIndex)
    {
        char id = ThemeId.FromIndex(themeIndex);
        AssetFile tiles = _installation.ReadFile($"data/bl320-{id}.dat");
        if (tiles.Data.Length != Width * Height)
        {
            throw new AssetException(tiles.Name, $"Expected an image of {Width} x {Height} pixels.");
        }

        Palette palette = new Palette(_installation.ReadFile($"data/pal0-{id}.dat"));
        BlendTable blendTable = new BlendTable(_installation.ReadFile($"data/al0-{id}.dat"), palette);
        return new ModelTexture(ConvertTiles(tiles.Data, palette), CreateFlames(tiles.Data, blendTable));
    }

    private static byte[] ConvertTiles(byte[] indices, Palette palette)
    {
        byte[] pixels = new byte[indices.Length * BytesPerPixel];
        for (int i = 0; i < indices.Length; i++)
        {
            int tile = i / Width / TileSize * ModelTexture.TilesPerRow + i % Width / TileSize;
            palette.GetColor(indices[i]).CopyTo(pixels.AsSpan(i * BytesPerPixel));
            if (indices[i] != 0 && indices[i] != GetFireBackground(indices, tile))
            {
                pixels[i * BytesPerPixel + 3] = byte.MaxValue;
            }
        }

        return pixels;
    }

    /// <summary>Returns the background color of a fire tile, or 0 for all other tiles.</summary>
    private static int GetFireBackground(byte[] indices, int tile)
    {
        int topLeft = indices[GetTileOffset(tile)];
        int topRight = indices[GetTileOffset(tile) + TileSize - 1];
        if (tile < FirstFireTile || tile > LastFireTile || topLeft != topRight)
        {
            return 0;
        }

        return topLeft;
    }

    private static byte[] CreateFlames(byte[] indices, BlendTable blendTable)
    {
        int width = ModelTexture.FlameFrameCount * TileSize;
        byte[] pixels = new byte[width * TileSize * BytesPerPixel];
        for (int i = 0; i < width * TileSize; i++)
        {
            int x = i % width;
            int y = i / width;
            int tileOffset = GetTileOffset(FlameTiles[x / TileSize]);
            int index = indices[tileOffset + y * Width + x % TileSize];
            if (index != 0)
            {
                blendTable.GetOverlayColor(index).CopyTo(pixels, i * BytesPerPixel);
            }
        }

        return pixels;
    }

    private static int GetTileOffset(int tile)
    {
        int column = tile % ModelTexture.TilesPerRow;
        int row = tile / ModelTexture.TilesPerRow;
        return (row * Width + column) * TileSize;
    }
}
