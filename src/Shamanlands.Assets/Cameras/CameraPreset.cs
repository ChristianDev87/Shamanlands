namespace Shamanlands.Assets.Cameras;

/// <summary>Camera parameters of one zoom level of the original.</summary>
public sealed class CameraPreset
{
    /// <summary>Initializes the camera preset.</summary>
    public CameraPreset(int pitch, int focalLength, int curvature, int distance, int verticalOffset)
    {
        Pitch = pitch;
        FocalLength = focalLength;
        Curvature = curvature;
        Distance = distance;
        VerticalOffset = verticalOffset;
    }

    /// <summary>Gets the downward angle from the horizon, 2048 units per turn.</summary>
    public int Pitch { get; }

    /// <summary>Gets the focal length in 1/32 pixels at a screen height of 480 pixels.</summary>
    public int FocalLength { get; }

    /// <summary>Gets the world curvature. The terrain drops by distance² * curvature / 4194304 cells.</summary>
    public int Curvature { get; }

    /// <summary>Gets the distance from the camera to its target, 256 units per cell.</summary>
    public int Distance { get; }

    /// <summary>Gets the offset of the target below the screen center in pixels.</summary>
    public int VerticalOffset { get; }
}
