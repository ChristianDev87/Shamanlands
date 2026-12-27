using Godot;

namespace Shamanlands.Client.Rendering;

/// <summary>The same world curvature as in <c>curvature.gdshaderinc</c>, for calculations outside of shaders.</summary>
internal static class WorldCurvature
{
    /// <summary>Additional slope behind the horizon.</summary>
    public const float SlopeBehindHorizon = 6;

    /// <summary>Range before the draw distance in which the terrain sinks, in cells.</summary>
    public const float SinkRange = 8;

    /// <summary>Depth to which the terrain sinks, in cells.</summary>
    public const float SinkDepth = 8;

    /// <summary>Returns how far the surface drops at a distance from the camera target, in cells.</summary>
    public static float GetDrop(float distance, float curvature, float horizonDistance)
    {
        float distanceBehindHorizon = Math.Max(distance - horizonDistance, 0);
        float sink = Mathf.SmoothStep(DrawDistance.Maximum - SinkRange, DrawDistance.Maximum, distance);
        return distance * distance * curvature + SlopeBehindHorizon * distanceBehindHorizon * curvature + sink * SinkDepth;
    }
}
