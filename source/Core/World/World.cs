namespace Shamanlands.Core;

/// <summary>
/// The whole game. Owns all areas and lets them act once per tick, always in the same order. The same map and seed
/// always lead to the same game.
/// </summary>
public sealed class World(MapLayout map, ulong seed)
{
    /// <summary>How many ticks the game runs per second, as in the original.</summary>
    public const int TicksPerSecond = 12;

    private readonly RandomSequence _random = new(seed);

    /// <summary>Ticks since the start.</summary>
    public int Tick { get; private set; }

    /// <summary>The ground everything stands on.</summary>
    public Terrain Terrain { get; } = map.Terrain;

    /// <summary>Where the tribes begin, one cell each.</summary>
    public IReadOnlyList<Cell> Starts { get; } = map.Starts;

    /// <summary>Moves the game on by one tick.</summary>
    public void Advance()
    {
        Tick++;
        // The areas act here, one line each. Their order is part of the rules of the game
    }

    /// <summary>Two worlds with the same checksum are in the same state.</summary>
    public ulong Checksum()
    {
        var sum = new Checksum();
        sum.Add(Tick);
        sum.Add(_random.State);
        foreach (int height in Terrain.Heights)
        {
            sum.Add(height);
        }

        return sum.Value;
    }
}
