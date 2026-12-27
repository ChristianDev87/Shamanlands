namespace Shamanlands.Core.Simulation;

/// <summary>Command of a player that sends people to a position.</summary>
public sealed class WalkCommand
{
    /// <summary>Initializes the command.</summary>
    public WalkCommand(int tribe, IReadOnlyList<int> personIds, int x, int y)
    {
        Tribe = tribe;
        PersonIds = personIds;
        X = x;
        Y = y;
    }

    /// <summary>Gets the tribe that gives the command. Other people do not obey.</summary>
    public int Tribe { get; }

    /// <summary>Gets the numbers of the people.</summary>
    public IReadOnlyList<int> PersonIds { get; }

    /// <summary>Gets the X position of the destination in map units.</summary>
    public int X { get; }

    /// <summary>Gets the Y position of the destination in map units.</summary>
    public int Y { get; }
}
