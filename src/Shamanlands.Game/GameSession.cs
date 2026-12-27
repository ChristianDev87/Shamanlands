using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.People;
using Shamanlands.Core.Simulation;

namespace Shamanlands.Game;

/// <summary>A running game: the simulation and its clock.</summary>
public sealed class GameSession
{
    /// <summary>Tribe of the player. In the original the player is always blue.</summary>
    public const int PlayerTribe = 0;

    private readonly List<WorldEvent> _events = new List<WorldEvent>();
    private readonly FixedTimestep _timestep = new FixedTimestep(World.TicksPerSecond);

    /// <summary>Starts a new game.</summary>
    public GameSession(GameMap map, ulong seed)
    {
        World = new World(map, seed);
    }

    /// <summary>Gets the simulation.</summary>
    public World World { get; }

    /// <summary>Gets the people that are selected by the player.</summary>
    public Selection Selection { get; } = new Selection();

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

    /// <summary>Gets what happened in the ticks of the last frame.</summary>
    public IReadOnlyList<WorldEvent> Events
    {
        get
        {
            return _events;
        }
    }

    /// <summary>Sends the selected people to a position in map units.</summary>
    public void SendSelection(int x, int y)
    {
        if (Selection.People.Count == 0)
        {
            return;
        }

        List<int> personIds = new List<int>();
        foreach (Person person in Selection.People)
        {
            personIds.Add(person.Id);
        }

        World.Enqueue(new WalkCommand(PlayerTribe, personIds, x, y));
    }

    /// <summary>Advances the simulation by the time of a frame.</summary>
    public void Update(TimeSpan frameTime)
    {
        _events.Clear();
        int tickCount = _timestep.Update(frameTime);
        for (int i = 0; i < tickCount; i++)
        {
            World.Tick();
            _events.AddRange(World.Events);
        }
    }
}
