using Godot;

namespace Shamanlands.Client.Cameras;

/// <summary>Converts positions on the screen to positions on the globe.</summary>
internal static class GlobeProjection
{
    /// <summary>Radius of the globe relative to the screen height, measured in the original.</summary>
    public const float Radius = 0.4f;

    /// <summary>
    /// Returns the offset from the center of the globe to the point on the map in cells, or <see langword="null"/>
    /// beside the globe.
    /// </summary>
    public static Vector2? FindOffset(Vector2 screenPosition, Vector2 screenSize, float mapSize)
    {
        Vector2 offset = (screenPosition - screenSize / 2) / screenSize.Y / Radius;
        float distance = offset.Length();
        if (distance >= 1)
        {
            return null;
        }

        // The map wraps around the globe once
        return offset.Normalized() * MathF.Asin(distance) / Mathf.Tau * mapSize;
    }
}
