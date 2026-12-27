using Shamanlands.Core.Common;
using Shamanlands.Core.MapGeneration;

namespace Shamanlands.Core.Simulation;

/// <summary>
/// Root of the simulation state. The same map and seed always produce the same sequence of states.
/// </summary>
public sealed class World
{
    /// <summary>Simulation ticks per second, as in the original.</summary>
    public const int TicksPerSecond = 12;

    private readonly DeterministicRandom _random;

    /// <summary>Initializes the world at tick zero.</summary>
    public World(GameMap map, ulong seed)
    {
        Map = map;
        _random = new DeterministicRandom(seed);
    }

    /// <summary>Gets the number of ticks since the start.</summary>
    public int CurrentTick { get; private set; }

    /// <summary>Gets the map.</summary>
    public GameMap Map { get; }

    /// <summary>Advances the simulation by one tick.</summary>
    public void Tick()
    {
        // Systems are updated here. The order is part of the game rules
        CurrentTick++;
    }

    /// <summary>Computes a checksum of the simulation state.</summary>
    public ulong ComputeChecksum()
    {
        Checksum checksum = new Checksum();
        checksum.Add(CurrentTick);
        checksum.Add(_random.State);
        foreach (int height in Map.Heightmap.Heights)
        {
            checksum.Add(height);
        }

        return checksum.Value;
    }
}
