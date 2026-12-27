using Shamanlands.Assets;
using Shamanlands.Assets.Themes;

namespace Shamanlands.Tests.Assets;

public sealed class TerrainThemeLoaderTests : IDisposable
{
    private const int ThemeIndex = 12;

    private readonly TemporaryInstallation _files = new TemporaryInstallation();

    public TerrainThemeLoaderTests()
    {
        byte[] palette = new byte[256 * 4];
        byte[] color = { 10, 20, 30 };
        color.CopyTo(palette, 7 * 4);
        byte[] colorIndices = new byte[TerrainTheme.ShadeCount * TerrainTheme.HeightCount];
        colorIndices[1] = 7;
        byte[] detailTexture = new byte[TerrainTheme.TextureSize * TerrainTheme.TextureSize];
        detailTexture[1] = 0xFF;

        _files.WriteFile("data/pal0-c.dat", palette);
        _files.WriteFile("data/bigf0-c.dat", colorIndices);
        _files.WriteFile("data/cliff0-c.dat", new byte[TerrainTheme.CliffColorCount * TerrainTheme.SlopeCount]);
        _files.WriteFile("data/disp0-c.dat", detailTexture);
        _files.WriteFile("data/watdisp.dat", new byte[TerrainTheme.TextureSize * TerrainTheme.TextureSize]);
    }

    public void Dispose()
    {
        _files.Dispose();
    }

    [Fact]
    public void Load_ValidFiles_ConvertsColorsAndDetailTexture()
    {
        TerrainTheme theme = new TerrainThemeLoader(_files.Open()).Load(ThemeIndex);

        Assert.Equal(new byte[] { 0, 0, 0, 10, 20, 30, 0 }, theme.Colors.Take(7));
        Assert.Equal(new byte[] { 128, 127 }, theme.DetailTexture.Take(2));
    }

    [Fact]
    public void Load_MissingSkyTextures_ReturnsThemeWithoutSky()
    {
        Assert.Null(new TerrainThemeLoader(_files.Open()).Load(ThemeIndex).Sky);
    }

    [Theory]
    [InlineData("data/bigf0-c.dat")]
    [InlineData("data/pal0-c.dat")]
    public void Load_InvalidFileSize_ThrowsAssetException(string fileName)
    {
        _files.WriteFile(fileName, new byte[100]);

        AssetException exception =
            Assert.Throws<AssetException>(() => new TerrainThemeLoader(_files.Open()).Load(ThemeIndex));
        Assert.Equal(fileName, exception.FileName);
    }

    // Requires the original game, skipped on the build server
    [Fact]
    public void Load_InstalledGame_LoadsAllThemes()
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        TerrainThemeLoader loader = new TerrainThemeLoader(installation);
        for (int i = 0; i < TerrainTheme.Count; i++)
        {
            Assert.Equal(TerrainTheme.ShadeCount * TerrainTheme.HeightCount * 3, loader.Load(i).Colors.Length);
        }
    }
}
