using Godot;

namespace Shamanlands.Client.Rendering;

/// <summary>A short-lived image that flies through the world.</summary>
internal sealed class Particle
{
    /// <summary>Gets the position on the map in cells.</summary>
    public required Vector2 Position { get; init; }

    /// <summary>Gets the height above sea level in cells.</summary>
    public required float Height { get; init; }

    /// <summary>Gets the movement per tick in cells. The y axis points up.</summary>
    public Vector3 Velocity { get; init; }

    /// <summary>Gets the time at which the particle appears, in ticks.</summary>
    public required double StartTick { get; init; }

    /// <summary>Gets the lifetime in ticks.</summary>
    public required float Duration { get; init; }

    /// <summary>Gets the width of the image in cells.</summary>
    public required float Size { get; init; }

    /// <summary>Gets the first image of the animation.</summary>
    public required int FirstImage { get; init; }

    /// <summary>Gets the number of images, which are distributed over the lifetime.</summary>
    public int ImageCount { get; init; } = 1;

    /// <summary>Gets the opacity from 0 to 1.</summary>
    public float Opacity { get; init; } = 1;

    /// <summary>Gets the distance by which the image is moved towards the camera, in cells.</summary>
    public float DepthOffset { get; init; }
}
