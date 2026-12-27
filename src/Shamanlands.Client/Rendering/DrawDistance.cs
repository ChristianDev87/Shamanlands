namespace Shamanlands.Client.Rendering;

/// <summary>Distances around the camera target in cells.</summary>
internal static class DrawDistance
{
    /// <summary>Distance of the horizon, measured in the original.</summary>
    public const float Horizon = 12.5f;

    /// <summary>Largest distance at which terrain and sea are drawn.</summary>
    public const float Maximum = 26;
}
