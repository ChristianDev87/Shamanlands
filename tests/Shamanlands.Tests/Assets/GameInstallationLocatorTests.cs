using Shamanlands.Assets;

namespace Shamanlands.Tests.Assets;

public sealed class GameInstallationLocatorTests : IDisposable
{
    private readonly TemporaryInstallation _files = new TemporaryInstallation();

    public void Dispose()
    {
        _files.Dispose();
    }

    [Theory]
    [InlineData("")]
    [InlineData("app")]
    public void Open_DirectoryWithGame_ReturnsInstallation(string subdirectory)
    {
        _files.WriteRequiredFiles(subdirectory);

        GameInstallation? installation = GameInstallationLocator.Open(_files.Directory);

        Assert.NotNull(installation);
        Assert.Equal(Path.Combine(_files.Directory, subdirectory), installation.RootDirectory);
        Assert.Equal(new byte[] { 1, 2 }, installation.ReadFile("data/VCONFIG0.DAT").Data);
    }

    [Fact]
    public void Open_DirectoryWithoutGame_ReturnsNull()
    {
        Assert.Null(GameInstallationLocator.Open(_files.Directory));
        Assert.Null(GameInstallationLocator.Open("/no/such/directory"));
    }

    [Fact]
    public void ReadFile_DifferentCase_FindsFile()
    {
        _files.WriteFile("Data/PAL0-C.DAT", new byte[] { 1, 2 });

        Assert.Equal(new byte[] { 1, 2 }, _files.Open().ReadFile("data/pal0-c.dat").Data);
    }

    [Fact]
    public void ReadFile_MissingFile_ThrowsAssetException()
    {
        AssetException exception = Assert.Throws<AssetException>(() => _files.Open().ReadFile("data/missing.dat"));

        Assert.Equal("data/missing.dat", exception.FileName);
    }
}
