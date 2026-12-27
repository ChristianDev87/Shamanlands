namespace Shamanlands.Core.Buildings;

/// <summary>A finished building on the map.</summary>
public sealed class Building
{
    /// <summary>Tribe of buildings that belong to nobody.</summary>
    public const int NoTribe = -1;

    /// <summary>Number of hut levels.</summary>
    public const int HutLevelCount = 3;

    /// <summary>Number of different looks of a hut.</summary>
    public const int HutStyleCount = 3;

    /// <summary>Initializes the building.</summary>
    public Building(BuildingType type, int tribe, int level, int style, BuildingPlacement placement)
    {
        Type = type;
        Tribe = tribe;
        Level = level;
        Style = style;
        Placement = placement;
    }

    /// <summary>Gets the type.</summary>
    public BuildingType Type { get; }

    /// <summary>Gets the tribe index or <see cref="NoTribe"/>.</summary>
    public int Tribe { get; }

    /// <summary>Gets the zero-based level of a hut. Other buildings always have level 0.</summary>
    public int Level { get; }

    /// <summary>Gets the look of a hut. It has no effect on the game.</summary>
    public int Style { get; }

    /// <summary>Gets the position on the map.</summary>
    public BuildingPlacement Placement { get; }
}
