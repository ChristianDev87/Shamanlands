namespace Shamanlands.Core.MapGeneration;

/// <summary>Brush that pulls the terrain towards building height.</summary>
internal sealed class FlattenBrush
{
    /// <summary>Initializes the flatten brush.</summary>
    public FlattenBrush(int radius, int strength)
    {
        Radius = radius;
        Strength = strength;
    }

    /// <summary>Gets the radius in cells.</summary>
    public int Radius { get; }

    /// <summary>Gets the share of the height difference that is removed, in tenths.</summary>
    public int Strength { get; }
}
