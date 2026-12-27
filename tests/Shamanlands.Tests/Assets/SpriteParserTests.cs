using Shamanlands.Assets;
using Shamanlands.Assets.Sprites;

namespace Shamanlands.Tests.Assets;

public sealed class SpriteParserTests
{
    [Fact]
    public void Parse_Runs_ReturnsPixels()
    {
        // First row: skip one pixel, then two pixels. Second row: one pixel with color 0
        byte[] sprite = { 0xFF, 2, 7, 8, 0, 1, 0, 0 };
        AssetFile file = new AssetFile("test.dat", SpriteArchive.Create(3, 2, new byte[] { 0, 0 }, sprite));

        Sprite result = SpriteParser.Parse(file, 1);

        Assert.Equal(3, result.Width);
        Assert.Equal(2, result.Height);
        Assert.Equal(new byte[] { 0, 7, 8, 0, 0, 0 }, result.Pixels);
        Assert.Equal(PixelKind.Transparent, result.PixelKinds[0]);
        Assert.Equal(PixelKind.Opaque, result.PixelKinds[3]);
        Assert.Equal(PixelKind.Transparent, result.PixelKinds[4]);
    }

    [Theory]
    [InlineData(new byte[] { 1, 5 })]
    [InlineData(new byte[] { 4, 5, 5, 5, 5, 0 })]
    public void Parse_InvalidRuns_ThrowsAssetException(byte[] sprite)
    {
        AssetFile file = new AssetFile("test.dat", SpriteArchive.Create(3, 1, sprite));

        Assert.Throws<AssetException>(() => SpriteParser.Parse(file, 0));
    }

    [Fact]
    public void Parse_UnknownSprite_ThrowsAssetException()
    {
        AssetFile file = new AssetFile("test.dat", SpriteArchive.Create(1, 1, new byte[] { 0 }));

        Assert.Throws<AssetException>(() => SpriteParser.Parse(file, 1));
    }

    [Fact]
    public void Parse_OtherFile_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => SpriteParser.Parse(new AssetFile("test.dat", new byte[100]), 0));
    }
}
