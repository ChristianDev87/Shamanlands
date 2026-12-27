using Shamanlands.Core.Common;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Navigation;
using Shamanlands.Core.People;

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
    private readonly WildmanBehavior _wildmanBehavior;
    private readonly List<Person> _people = new List<Person>();

    /// <summary>Initializes the world at tick zero.</summary>
    public World(GameMap map, ulong seed)
    {
        Map = map;
        _random = new DeterministicRandom(seed);
        _terrain = new WalkableTerrain(map.Heightmap, map.Objects.Buildings);
        _movement = new MovementSystem(_terrain);
        _wildmanBehavior = new WildmanBehavior(_terrain, map.Objects.Trees, _movement, _random);
        foreach (PersonPlacement placement in map.Objects.People)
        {
            AddPerson(placement);
        }
    }

    /// <summary>Gets the number of ticks since the start.</summary>
    public int CurrentTick { get; private set; }

    /// <summary>Gets the map.</summary>
    public GameMap Map { get; }

    /// <summary>Gets all people.</summary>
    public IReadOnlyList<Person> People
    {
        get
        {
            return _people;
        }
    }

    /// <summary>Advances the simulation by one tick.</summary>
    public void Tick()
    {
        // The order of the systems is part of the game rules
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
        }

        foreach (int height in Map.Heightmap.Heights)
        {
            checksum.Add(height);
        }

        return checksum.Value;
    }

    /// <summary>Sends a person to a position. Returns <see langword="false"/> if there is no path.</summary>
    public bool WalkTo(Person person, int x, int y)
    {
        return _movement.WalkTo(person, x, y);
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
