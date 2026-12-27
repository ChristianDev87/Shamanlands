using Godot;
using Shamanlands.Assets.Cameras;

namespace Shamanlands.Client.Cameras;

/// <summary>Camera settings of all zoom levels, ordered from near to far.</summary>
internal sealed class ZoomLevels
{
    private const float FocalLengthUnitsPerPixel = 32;
    private const float DistanceUnitsPerCell = 256;
    private const float AngleUnitsPerTurn = 2048;
    private const float CurvatureUnits = 4194304;

    // The effective curvature of the original at 640 x 480 is lower than the configured value (measured)
    private const float CurvatureScale = 0.79f;

    private readonly CameraSettings[] _levels;

    /// <summary>Initializes the zoom levels with default settings.</summary>
    public ZoomLevels()
    {
        _levels = new CameraSettings[]
        {
            new CameraSettings(pitch: 0.18f, focalLength: 2400, curvature: 0.011f, distance: 25, verticalOffset: 120),
            new CameraSettings(pitch: 0.35f, focalLength: 1300, curvature: 0.0085f, distance: 25, verticalOffset: 16),
            new CameraSettings(pitch: 0.97f, focalLength: 1200, curvature: 0, distance: 25, verticalOffset: 16),
        };
    }

    /// <summary>Initializes the zoom levels with the presets of the original.</summary>
    public ZoomLevels(IReadOnlyList<CameraPreset> presets)
    {
        _levels = new CameraSettings[presets.Count];
        for (int i = 0; i < presets.Count; i++)
        {
            _levels[i] = ConvertPreset(presets[i]);
        }
    }

    /// <summary>Gets the number of zoom levels.</summary>
    public int Count
    {
        get
        {
            return _levels.Length;
        }
    }

    /// <summary>Gets the settings of a zoom level.</summary>
    public CameraSettings this[int level]
    {
        get
        {
            return _levels[level];
        }
    }

    private static CameraSettings ConvertPreset(CameraPreset preset)
    {
        return new CameraSettings(
        pitch: preset.Pitch * Mathf.Tau / AngleUnitsPerTurn,
        focalLength: preset.FocalLength / FocalLengthUnitsPerPixel,
        curvature: preset.Curvature / CurvatureUnits * CurvatureScale,
        distance: preset.Distance / DistanceUnitsPerCell,
        verticalOffset: preset.VerticalOffset);
    }
}
