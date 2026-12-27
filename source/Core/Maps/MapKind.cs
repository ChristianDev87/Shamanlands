namespace Shamanlands.Core;

/// <summary>Basic shape of a random map.</summary>
public enum MapKind
{
    /// <summary>Connected land with hills.</summary>
    HillCountry,

    /// <summary>One large island per tribe and small ones in between.</summary>
    Islands,

    /// <summary>Ridges with paths through them.</summary>
    Mountains,

    /// <summary>Flat land with many lakes.</summary>
    Lakeland,

    /// <summary>A sea in the middle, land all around.</summary>
    RingSea,
}
