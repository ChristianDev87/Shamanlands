namespace Shamanlands.Client.Cameras;

/// <summary>Camera parameters of a zoom level.</summary>
internal sealed class CameraSettings
{
    /// <summary>Initializes the camera settings.</summary>
    public CameraSettings(float pitch, float focalLength, float curvature, float distance, float verticalOffset)
    {
        Pitch = pitch;
        FocalLength = focalLength;
        Curvature = curvature;
        Distance = distance;
        VerticalOffset = verticalOffset;
    }

    /// <summary>Gets the downward angle from the horizon in radians.</summary>
    public float Pitch { get; }

    /// <summary>Gets the focal length in pixels at a screen height of 480 pixels.</summary>
    public float FocalLength { get; }

    /// <summary>Gets the world curvature. The terrain drops by distance² * curvature.</summary>
    public float Curvature { get; }

    /// <summary>Gets the distance from the camera to its target in cells.</summary>
    public float Distance { get; }

    /// <summary>Gets the offset of the target below the screen center in pixels.</summary>
    public float VerticalOffset { get; }
}
