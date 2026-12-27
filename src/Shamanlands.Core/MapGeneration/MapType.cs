namespace Shamanlands.Core.MapGeneration;

/// <summary>Terrain type of a generated map.</summary>
public enum MapType
{
    /// <summary>Connected land with hills.</summary>
    Hills,

    /// <summary>One large island per tribe and small islands in between.</summary>
    Islands,

    /// <summary>Mountain ridges with passes.</summary>
    Mountains,

    /// <summary>Flat land with many lakes.</summary>
    Lakes,

    /// <summary>Land around a central sea.</summary>
    InlandSea,
}
