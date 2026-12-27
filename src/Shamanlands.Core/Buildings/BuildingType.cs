namespace Shamanlands.Core.Buildings;

/// <summary>Type of a building.</summary>
public enum BuildingType
{
    /// <summary>Houses followers and produces new ones.</summary>
    Hut,

    /// <summary>Extends the view and the range of a single follower.</summary>
    GuardTower,

    /// <summary>Trains preachers.</summary>
    Temple,

    /// <summary>Trains spies.</summary>
    SpyHut,

    /// <summary>Trains warriors.</summary>
    WarriorHut,

    /// <summary>Trains firewarriors.</summary>
    FirewarriorHut,

    /// <summary>Builds boats.</summary>
    BoatHut,

    /// <summary>Builds airships.</summary>
    AirshipHut,

    /// <summary>Teaches a spell or a building to a shaman.</summary>
    Vault,

    /// <summary>Holds a captured shaman.</summary>
    Prison,
}
