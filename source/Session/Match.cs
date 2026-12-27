using Shamanlands.Core;

namespace Shamanlands.Session;

/// <summary>
/// One running game: the world and the clock that drives it. The same map and seed always lead to the same game.
/// </summary>
public sealed class Match(MapLayout map, ulong seed)
{
    private readonly TickClock _clock = new(World.TicksPerSecond);

    /// <summary>Everything there is to see. Only the match itself may change it.</summary>
    public World World { get; } = new(map, seed);

    /// <summary>Time has passed, the world catches up with it.</summary>
    public void PassTime(TimeSpan time)
    {
        int due = _clock.Pass(time);
        for (int i = 0; i < due; i++)
        {
            World.Advance();
        }
    }
}
