using System.Buffers.Binary;

namespace Shamanlands.Assets.Cameras;

/// <summary>Parses the camera configuration (data/VCONFIG0.DAT).</summary>
public static class CameraPresetParser
{
    // The file contains five presets per screen resolution. The first ones are for 640 x 480
    private const int PresetSize = 94;
    private const int PresetCount = 5;

    private const int CurvatureOffset = 0;
    private const int FocalLengthOffset = 8;
    private const int DistanceOffset = 16;
    private const int PitchOffset = 32;
    private const int VerticalOffsetOffset = 44;

    private const int UnitsPerTurn = 2048;

    // Presets of the three zoom levels, from near to far
    private static readonly int[] ZoomLevelPresets = { 3, 0, 2 };

    /// <summary>Parses the presets of the three zoom levels, ordered from near to far.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public static IReadOnlyList<CameraPreset> Parse(AssetFile file)
    {
        if (file.Data.Length < PresetCount * PresetSize)
        {
            throw new AssetException(file.Name, "The file is too short.");
        }

        List<CameraPreset> presets = new List<CameraPreset>();
        foreach (int index in ZoomLevelPresets)
        {
            presets.Add(ParsePreset(file.Data.AsSpan(index * PresetSize, PresetSize)));
        }

        return presets;
    }

    private static CameraPreset ParsePreset(ReadOnlySpan<byte> data)
    {
        int pitch = BinaryPrimitives.ReadInt32LittleEndian(data[PitchOffset..]);
        return new CameraPreset(
            pitch: (UnitsPerTurn - pitch) % UnitsPerTurn,
            focalLength: BinaryPrimitives.ReadInt32LittleEndian(data[FocalLengthOffset..]),
            curvature: BinaryPrimitives.ReadInt32LittleEndian(data[CurvatureOffset..]),
            distance: BinaryPrimitives.ReadInt32LittleEndian(data[DistanceOffset..]),
            verticalOffset: BinaryPrimitives.ReadInt16LittleEndian(data[VerticalOffsetOffset..]));
    }
}
