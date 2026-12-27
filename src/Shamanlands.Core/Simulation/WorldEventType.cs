namespace Shamanlands.Core.Simulation;

/// <summary>Events that can be seen or heard but do not influence the simulation.</summary>
public enum WorldEventType
{
    /// <summary>A shaman begins to let her stone circle rise.</summary>
    StoneCircleStarted,

    /// <summary>Some of the stones rise.</summary>
    StonesRising,

    /// <summary>A wildman joins a tribe.</summary>
    WildmanConverted,
}
