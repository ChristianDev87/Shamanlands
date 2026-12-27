using Godot;
using Shamanlands.Original;

namespace Shamanlands.View;

/// <summary>Everything that changes when the camera goes closer or further away.</summary>
/// <param name="Tilt">Downwards from the horizon, in radians.</param>
/// <param name="FocalLength">In lines of a screen that has 480 of them.</param>
/// <param name="Bend">The ground sinks by this times the squared distance.</param>
/// <param name="Distance">From the eye to the point it looks at, in cells.</param>
/// <param name="ShiftDown">So many lines the point lies below the middle of the screen.</param>
internal readonly record struct CameraLook(float Tilt, float FocalLength, float Bend, float Distance, float ShiftDown)
{
    private const float FocalLengthSteps = 32;
    private const float RadiansPerStep = Mathf.Tau / 2048;
    private const float StepsPerCell = 256;
    private const float BendSteps = 4194304;

    // With the number from the file distant land ends up too low. Measured on the running original at 640 x 480 in the
    // closest and in the normal level: with this share the horizon is where it should be
    private const float BendShare = 0.78f;

    /// <summary>Without the original these have to do, from close by to far away.</summary>
    public static readonly IReadOnlyList<CameraLook> Substitutes =
    [
        new(Tilt: 0.18f, FocalLength: 2400, Bend: 0.011f, Distance: 25, ShiftDown: 120),
        new(Tilt: 0.35f, FocalLength: 1300, Bend: 0.0085f, Distance: 25, ShiftDown: 16),
        new(Tilt: 0.97f, FocalLength: 1200, Bend: 0, Distance: 25, ShiftDown: 16),
    ];

    /// <summary>The look of a level of the original.</summary>
    public static CameraLook From(ViewLevel level) => new(
        Tilt: level.Tilt * RadiansPerStep,
        FocalLength: level.FocalLength / FocalLengthSteps,
        Bend: level.Bend / BendSteps * BendShare,
        Distance: level.Distance / StepsPerCell,
        ShiftDown: level.ShiftDown);

    /// <summary>On the way to another look: 0 is this one, 1 the other one.</summary>
    public CameraLook Towards(CameraLook other, float share) => new(
        Mathf.Lerp(Tilt, other.Tilt, share),
        Mathf.Lerp(FocalLength, other.FocalLength, share),
        Mathf.Lerp(Bend, other.Bend, share),
        Mathf.Lerp(Distance, other.Distance, share),
        Mathf.Lerp(ShiftDown, other.ShiftDown, share));
}
