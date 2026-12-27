using Shamanlands.Assets;
using Shamanlands.Assets.Models;
using Shamanlands.Assets.Themes;

namespace Shamanlands.Tests.Assets;

public sealed class ModelTextureLoaderTests : IDisposable
{
    private const int ThemeIndex = 12;
    private const int AtlasWidth = 256;
    private const int FirstFlameOffset = (92 / 8 * AtlasWidth + 92 % 8) * 32;

    private readonly TemporaryInstallation _files = new TemporaryInstallation();
    private readonly byte[] _tiles = new byte[AtlasWidth * 1024];

    public ModelTextureLoaderTests()
    {
        // 1 is black, 2 is white, 3 is red
        byte[] palette = new byte[256 * 4];
        byte[] colors = { 0, 0, 0, 0, 255, 255, 255, 0, 200, 0, 0, 0 };
        colors.CopyTo(palette, 4);

        // Color 3 is opaque, color 4 is invisible
        byte[] blendTable = new byte[256 * 256];
        blendTable[3 * 256 + 1] = 3;
        blendTable[3 * 256 + 2] = 3;
        blendTable[4 * 256 + 1] = 1;
        blendTable[4 * 256 + 2] = 2;

        _files.WriteFile("data/pal0-c.dat", palette);
        _files.WriteFile("data/al0-c.dat", blendTable);
        _files.WriteFile("data/BL320-C.DAT", _tiles);
    }

    public void Dispose()
    {
        _files.Dispose();
    }

    [Fact]
    public void Load_Tiles_MakesColorZeroTransparent()
    {
        _tiles[1] = 3;

        Assert.Equal(new byte[] { 0, 0, 0, 0, 200, 0, 0, 255 }, LoadTexture().Tiles.Take(8));
    }

    [Fact]
    public void Load_FireTile_MakesBackgroundTransparent()
    {
        // The upper corners of the tile have the background color
        _tiles[FirstFlameOffset] = 2;
        _tiles[FirstFlameOffset + 1] = 3;
        _tiles[FirstFlameOffset + 31] = 2;

        byte[] tiles = LoadTexture().Tiles;

        Assert.Equal(0, tiles[FirstFlameOffset * 4 + 3]);
        Assert.Equal(255, tiles[(FirstFlameOffset + 1) * 4 + 3]);
    }

    [Fact]
    public void Load_Flames_ConvertsBlendTableToOpacity()
    {
        _tiles[FirstFlameOffset] = 3;
        _tiles[FirstFlameOffset + 1] = 4;

        Assert.Equal(new byte[] { 200, 0, 0, 255, 0, 0, 0, 0 }, LoadTexture().Flames.Take(8));
    }

    [Fact]
    public void Load_InvalidFileSize_ThrowsAssetException()
    {
        _files.WriteFile("data/BL320-C.DAT", new byte[100]);

        Assert.Throws<AssetException>(() => new ModelTextureLoader(_files.Open()).Load(ThemeIndex));
    }

    // Requires the original game, skipped on the build server
    [Fact]
    public void Load_InstalledGame_LoadsAllThemes()
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        ModelTextureLoader loader = new ModelTextureLoader(installation);
        for (int i = 0; i < TerrainTheme.Count; i++)
        {
            Assert.Contains(loader.Load(i).Tiles, value => value == byte.MaxValue);
        }
    }

    private ModelTexture LoadTexture()
    {
        _files.WriteFile("data/BL320-C.DAT", _tiles);
        return new ModelTextureLoader(_files.Open()).Load(ThemeIndex);
    }
}
