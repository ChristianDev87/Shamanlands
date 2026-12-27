using Shamanlands.Core.Common;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Navigation;
using Shamanlands.Core.People;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Simulation;

/// <summary>
/// Root of the simulation state. The same map and seed always produce the same sequence of states.
/// </summary>
public sealed class World
{
    /// <summary>Simulation ticks per second, as in the original.</summary>
    public const int TicksPerSecond = 12;

    private readonly DeterministicRandom _random;
    private readonly WalkableTerrain _terrain;
    private readonly MovementSystem _movement;
    private readonly GroupMovement _groupMovement;
    private readonly WildmanBehavior _wildmanBehavior;
    private readonly List<Person> _people = new List<Person>();
    private readonly List<WorldEvent> _events = new List<WorldEvent>();
    private readonly SummoningSystem _summoning;
    private readonly List<WalkCommand> _commands = new List<WalkCommand>();

    /// <summary>Initializes the world at tick zero.</summary>
    public World(GameMap map, ulong seed)
    {
        Map = map;
        Heightmap = new Heightmap(map.Heightmap.Grid, map.Heightmap.Heights.ToArray());
        _random = new DeterministicRandom(seed);
        _terrain = new WalkableTerrain(Heightmap, map.Objects.Buildings);
        _movement = new MovementSystem(_terrain);
        _groupMovement = new GroupMovement(_terrain);
        _wildmanBehavior = new WildmanBehavior(_terrain, map.Objects.Trees, _movement, _random);
        foreach (PersonPlacement placement in map.Objects.People)
        {
            AddPerson(placement);
        }

        _summoning = new SummoningSystem(this, _terrain, _movement, _random);
    }

    /// <summary>Gets the number of ticks since the start.</summary>
    public int CurrentTick { get; private set; }

    /// <summary>Gets the initial state of the map.</summary>
    public GameMap Map { get; }

    /// <summary>Gets the current terrain.</summary>
    public Heightmap Heightmap { get; }

    /// <summary>Gets what happened in the last tick.</summary>
    public IReadOnlyList<WorldEvent> Events
    {
        get
        {
            return _events;
        }
    }

    /// <summary>Gets all people.</summary>
    public IReadOnlyList<Person> People
    {
        get
        {
            return _people;
        }
    }

    /// <summary>Adds a command that is carried out at the start of the next tick.</summary>
    public void Enqueue(WalkCommand command)
    {
        _commands.Add(command);
    }

    /// <summary>Advances the simulation by one tick.</summary>
    public void Tick()
    {
        _events.Clear();

        // The order of the systems is part of the game rules
        foreach (WalkCommand command in _commands)
        {
            Execute(command);
        }

        _commands.Clear();
        _summoning.Tick(CurrentTick + 1);
        foreach (Person person in _people)
        {
            if (person.Type == PersonType.Wildman)
            {
                _wildmanBehavior.Tick(person);
            }
        }

        _movement.Tick(_people);
        CurrentTick++;
    }

    /// <summary>Computes a checksum of the simulation state.</summary>
    public ulong ComputeChecksum()
    {
        Checksum checksum = new Checksum();
        checksum.Add(CurrentTick);
        checksum.Add(_random.State);
        foreach (Person person in _people)
        {
            checksum.Add(person.X);
            checksum.Add(person.Y);
            checksum.Add((int)person.Activity);
            checksum.Add(person.Tribe);
        }

        foreach (int height in Heightmap.Heights)
        {
            checksum.Add(height);
        }

        return checksum.Value;
    }

    /// <summary>Sends a person to a position. Returns <see langword="false"/> if there is no path.</summary>
    public bool WalkTo(Person person, int x, int y)
    {
        _summoning.Release(person);
        return _movement.WalkTo(person, x, y);
    }

    /// <summary>Reports something that can be seen or heard.</summary>
    internal void AddEvent(WorldEvent worldEvent)
    {
        _events.Add(worldEvent);
    }

    private void Execute(WalkCommand command)
    {
        List<Person> group = new List<Person>();
        foreach (int id in command.PersonIds)
        {
            if (id < 0 || id >= _people.Count)
            {
                continue;
            }

            Person person = _people[id];
            bool isObeying = person.Tribe == command.Tribe && person.Activity != PersonActivity.Summoning;
            if (isObeying && !group.Contains(person))
            {
                _summoning.Release(person);
                group.Add(person);
            }
        }

        _groupMovement.WalkTo(group, command.X, command.Y);
    }

    private void AddPerson(PersonPlacement placement)
    {
        Person person = new Person(_people.Count, placement);
        _people.Add(person);
        if (person.Type == PersonType.Wildman)
        {
            _wildmanBehavior.Initialize(person);
        }
    }
}
