using System.Buffers.Binary;
using Shamanlands.Assets;
using Shamanlands.Assets.Cameras;

namespace Shamanlands.Tests.Assets;

public sealed class CameraPresetParserTests
{
    private const int PresetSize = 94;

    [Fact]
    public void Parse_NearestZoomLevel_UsesFourthPreset()
    {
        byte[] data = new byte[5 * PresetSize];
        Span<byte> preset = data.AsSpan(3 * PresetSize);
        BinaryPrimitives.WriteInt32LittleEndian(preset, 300);
        BinaryPrimitives.WriteInt32LittleEndian(preset[8..], 6400);
        BinaryPrimitives.WriteInt32LittleEndian(preset[16..], 2560);
        BinaryPrimitives.WriteInt32LittleEndian(preset[32..], 2048 - 100);
        BinaryPrimitives.WriteInt16LittleEndian(preset[44..], -16);

        IReadOnlyList<CameraPreset> presets = CameraPresetParser.Parse(new AssetFile("test.dat", data));

        Assert.Equal(3, presets.Count);
        Assert.Equal(100, presets[0].Pitch);
        Assert.Equal(6400, presets[0].FocalLength);
        Assert.Equal(300, presets[0].Curvature);
        Assert.Equal(2560, presets[0].Distance);
        Assert.Equal(-16, presets[0].VerticalOffset);
    }

    [Fact]
    public void Parse_FileTooShort_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => CameraPresetParser.Parse(new AssetFile("test.dat", new byte[10])));
    }

    // Requires the original game, skipped on the build server
    [Fact]
    public void Parse_InstalledGame_PitchIncreasesWithDistance()
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        IReadOnlyList<CameraPreset> presets = CameraPresetParser.Parse(installation.ReadFile("data/VCONFIG0.DAT"));

        Assert.True(presets[0].Pitch < presets[1].Pitch);
        Assert.True(presets[1].Pitch < presets[2].Pitch);
    }
}
