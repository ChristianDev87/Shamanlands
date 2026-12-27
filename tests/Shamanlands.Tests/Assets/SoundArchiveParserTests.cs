using System.Buffers.Binary;
using Shamanlands.Assets;
using Shamanlands.Assets.Sounds;

namespace Shamanlands.Tests.Assets;

public sealed class SoundArchiveParserTests
{
    private const int HeaderStart = 8;
    private const int HeaderSize = 40;

    [Fact]
    public void Parse_ValidArchive_ReturnsRecording()
    {
        SoundClip clip = Parse(CreateArchive(bitsPerSample: 16), index: 0);

        Assert.Equal(22050, clip.SampleRate);
        Assert.False(clip.IsStereo);
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, clip.Samples);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void Parse_UnknownIndex_ThrowsAssetException(int index)
    {
        Assert.Throws<AssetException>(() => Parse(CreateArchive(bitsPerSample: 16), index));
    }

    [Fact]
    public void Parse_UnsupportedFormat_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => Parse(CreateArchive(bitsPerSample: 8), index: 0));
    }

    [Fact]
    public void Parse_TruncatedFile_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => Parse(CreateArchive(bitsPerSample: 16)[..^1], index: 0));
    }

    // Requires the original game, skipped on the build server
    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(66)]
    public void Parse_InstalledGame_ReturnsSound(int index)
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        using Stream stream = installation.OpenFile("Sound/Soundd2.sdt");
        SoundClip clip = SoundArchiveParser.Parse(stream, "Soundd2.sdt", index);

        Assert.Equal(22050, clip.SampleRate);
        Assert.InRange(clip.Samples.Length, 40000, 400000);
    }

    private static SoundClip Parse(byte[] archive, int index)
    {
        using MemoryStream stream = new MemoryStream(archive);
        return SoundArchiveParser.Parse(stream, "test", index);
    }

    private static byte[] CreateArchive(byte bitsPerSample)
    {
        byte[] data = new byte[HeaderStart + HeaderSize + 4];
        BinaryPrimitives.WriteInt32LittleEndian(data, 1);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(4), HeaderStart);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(HeaderStart), HeaderSize);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(HeaderStart + 4), 4);
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(HeaderStart + 24), 22050);
        data[HeaderStart + 26] = bitsPerSample;
        data[HeaderStart + 27] = 2;
        new byte[] { 1, 2, 3, 4 }.CopyTo(data, HeaderStart + HeaderSize);
        return data;
    }
}
