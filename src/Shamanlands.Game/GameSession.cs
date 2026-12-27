using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Simulation;

namespace Shamanlands.Game;

/// <summary>A running game: the simulation and its clock.</summary>
public sealed class GameSession
{
    private readonly FixedTimestep _timestep = new FixedTimestep(World.TicksPerSecond);

    /// <summary>Starts a new game.</summary>
    public GameSession(GameMap map, ulong seed)
    {
        World = new World(map, seed);
    }

    /// <summary>Gets the simulation.</summary>
    public World World { get; }

    /// <summary>Gets the time since the start in ticks, including the fraction of the current tick.</summary>
    public double TickTime
    {
        get
        {
            return World.CurrentTick + _timestep.Alpha;
        }
    }

    /// <summary>Gets the progress from the last tick to the next one, from 0 to 1.</summary>
    public double TickProgress
    {
        get
        {
            return _timestep.Alpha;
        }
    }

    /// <summary>Advances the simulation by the time of a frame.</summary>
    public void Update(TimeSpan frameTime)
    {
        int tickCount = _timestep.Update(frameTime);
        for (int i = 0; i < tickCount; i++)
        {
            World.Tick();
        }
    }
}
