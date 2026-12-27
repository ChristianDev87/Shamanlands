using Shamanlands.Assets;
using Shamanlands.Assets.Levels;

namespace Shamanlands.Tests.Assets;

public sealed class LevelHeaderParserTests
{
    private const int ThemeOffset = 96;
    private const int CameraOffset = 612;

    private readonly byte[] _data = new byte[616];

    [Fact]
    public void Parse_StartCamera_ConvertsPosition()
    {
        byte[] camera = { 42, 166, 120, 4 };
        camera.CopyTo(_data, CameraOffset);

        LevelHeader header = LevelHeaderParser.Parse(new AssetFile("test.hdr", _data));

        Assert.NotNull(header.StartCamera);
        Assert.Equal(21 * 512, header.StartCamera.X);
        Assert.Equal((128 - 83) * 512, header.StartCamera.Y);
        Assert.Equal(1144, header.StartCamera.Heading);
    }

    [Fact]
    public void Parse_NoStartCamera_ReturnsNull()
    {
        Assert.Null(LevelHeaderParser.Parse(new AssetFile("test.hdr", _data)).StartCamera);
    }

    [Fact]
    public void Parse_Theme_ReturnsIndex()
    {
        _data[ThemeOffset] = 12;

        Assert.Equal(12, LevelHeaderParser.Parse(new AssetFile("test.hdr", _data)).ThemeIndex);
    }

    [Fact]
    public void Parse_ModelBank_ReturnsIndex()
    {
        _data[ThemeOffset + 1] = 6;

        Assert.Equal(6, LevelHeaderParser.Parse(new AssetFile("test.hdr", _data)).ModelBankIndex);
    }

    [Fact]
    public void Parse_UnknownTheme_ThrowsAssetException()
    {
        _data[ThemeOffset] = 36;

        Assert.Throws<AssetException>(() => LevelHeaderParser.Parse(new AssetFile("test.hdr", _data)));
    }

    [Fact]
    public void Parse_FileTooShort_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => LevelHeaderParser.Parse(new AssetFile("test.hdr", new byte[600])));
    }
}
