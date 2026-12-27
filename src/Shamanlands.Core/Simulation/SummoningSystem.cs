using Shamanlands.Core.Common;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Navigation;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Simulation;

/// <summary>
/// The start of a level: each shaman lets her stone circle rise while her people pray around her. The wildmen inside
/// join her tribe. All ticks were measured in the original.
/// </summary>
internal sealed class SummoningSystem
{
    private const int UnitsPerCell = Heightmap.UnitsPerCell;

    private const int StartTick = 14;
    private const int FirstTurnTick = 37;
    private const int TicksPerTurn = 2;
    private const int TicksPerRumble = 4;
    private const int LastRumbleTick = 49;
    private const int LastTick = 53;

    private const int MaxWorshipperDistance = 4 * UnitsPerCell;
    private const int ConversionRadius = 2;
    private const int TicksPerRing = 3;

    // First tick and range of the random tick in which people kneel down
    private const int MinPrayerTick = 20;
    private const int PrayerTickRange = 41;
    private const int MinConvertedPrayerDelay = 17;
    private const int ConvertedPrayerDelayRange = 21;

    // The shaman looks at each stone while it rises
    private static readonly Cell[] TurnDirections =
    {
        new Cell(-1, -1), new Cell(-1, 0), new Cell(-1, 1), new Cell(0, 1),
        new Cell(1, 1), new Cell(1, 0), new Cell(1, -1), new Cell(0, -1),
    };

    private readonly World _world;
    private readonly MovementSystem _movement;
    private readonly WalkableTerrain _terrain;
    private readonly DeterministicRandom _random;
    private readonly StoneCircleLeveler _leveler;
    private readonly List<(StoneCircle Circle, Person Shaman)> _summonings = new List<(StoneCircle Circle, Person Shaman)>();
    private readonly List<Worshipper> _worshippers = new List<Worshipper>();

    /// <summary>Initializes the system and lets the shamans begin.</summary>
    public SummoningSystem(World world, WalkableTerrain terrain, MovementSystem movement, DeterministicRandom random)
    {
        _world = world;
        _terrain = terrain;
        _movement = movement;
        _random = random;
        MapObjects objects = world.Map.Objects;
        _leveler = new StoneCircleLeveler(world.Heightmap, objects.Buildings);
        foreach (StoneCircle circle in objects.StoneCircles)
        {
            foreach (Person person in world.People)
            {
                if (person.Type == PersonType.Shaman && person.Tribe == circle.Tribe)
                {
                    Start(circle, person);
                    break;
                }
            }
        }
    }

    /// <summary>Updates all circles.</summary>
    /// <param name="tick">Number of the current tick, starting with 1.</param>
    public void Tick(int tick)
    {
        foreach ((StoneCircle circle, Person shaman) in _summonings)
        {
            _leveler.Update(circle, tick);
            ConvertWildmen(circle, shaman, tick);
            UpdateShaman(shaman, tick);
        }

        foreach (Worshipper worshipper in _worshippers)
        {
            Person person = worshipper.Person;
            if (!worshipper.IsPraying && tick >= worshipper.PrayerTick && person.Activity == PersonActivity.Standing)
            {
                worshipper.IsPraying = true;
                person.Activity = PersonActivity.Praying;
                Face(person, worshipper.Shaman.X, worshipper.Shaman.Y);
            }
        }

        if (tick >= LastTick)
        {
            _summonings.Clear();
        }
    }

    /// <summary>Lets a person obey a command instead of praying.</summary>
    public void Release(Person person)
    {
        for (int i = _worshippers.Count - 1; i >= 0; i--)
        {
            if (_worshippers[i].Person == person)
            {
                _worshippers.RemoveAt(i);
            }
        }
    }

    private void Start(StoneCircle circle, Person shaman)
    {
        shaman.Activity = PersonActivity.Summoning;
        shaman.DirectionX = 0;
        shaman.DirectionY = -1;
        _summonings.Add((circle, shaman));

        int count = 0;
        foreach (Person person in _world.People)
        {
            bool isWorshipper = person.Type == PersonType.Brave && person.Tribe == circle.Tribe &&
                GetDistance(person, shaman) < MaxWorshipperDistance;
            if (!isWorshipper || count == StoneCircle.WorshipperOffsets.Count)
            {
                continue;
            }

            (int x, int y) = GetPlace(shaman, StoneCircle.WorshipperOffsets[count]);
            count++;
            if (_terrain.HasFooting(WalkableTerrain.GetCell(x, y)))
            {
                person.X = x;
                person.Y = y;
                person.PreviousX = x;
                person.PreviousY = y;
                int prayerTick = MinPrayerTick + _random.Next(PrayerTickRange);
                _worshippers.Add(new Worshipper(person, shaman, x, y, prayerTick));
            }
        }
    }

    private void UpdateShaman(Person shaman, int tick)
    {
        if (tick == StartTick)
        {
            _world.AddEvent(new WorldEvent(WorldEventType.StoneCircleStarted, shaman.X, shaman.Y));
        }

        if (tick < FirstTurnTick || shaman.Activity != PersonActivity.Summoning)
        {
            return;
        }

        if (tick <= LastRumbleTick && (tick - FirstTurnTick) % TicksPerRumble == 0)
        {
            _world.AddEvent(new WorldEvent(WorldEventType.StonesRising, shaman.X, shaman.Y));
        }

        int turn = Math.Min((tick - FirstTurnTick) / TicksPerTurn, TurnDirections.Length - 1);
        shaman.DirectionX = TurnDirections[turn].X;
        shaman.DirectionY = TurnDirections[turn].Y;
        if (tick >= LastTick)
        {
            shaman.Activity = PersonActivity.Standing;
        }
    }

    /// <summary>Converts the wildmen whose cell is flattened in this tick.</summary>
    private void ConvertWildmen(StoneCircle circle, Person shaman, int tick)
    {
        foreach (Person person in _world.People)
        {
            if (person.Type == PersonType.Wildman && GetConversionTick(circle, person) == tick)
            {
                Convert(person, shaman, tick);
            }
        }
    }

    /// <summary>Returns the tick in which a wildman at this position is converted, or -1 if he is too far away.</summary>
    private int GetConversionTick(StoneCircle circle, Person person)
    {
        Cell cell = WalkableTerrain.GetCell(person.X, person.Y);
        int offsetX = _terrain.GetOffset(circle.Center.X * UnitsPerCell, cell.X * UnitsPerCell) / UnitsPerCell;
        int offsetY = _terrain.GetOffset(circle.Center.Y * UnitsPerCell, cell.Y * UnitsPerCell) / UnitsPerCell;
        if (Math.Abs(offsetX) > ConversionRadius || Math.Abs(offsetY) > ConversionRadius)
        {
            return -1;
        }

        // The original measures the distance from different corners of the cell along both axes
        int distanceX = Math.Max(Math.Max(-offsetX, offsetX - 1), 0);
        int distanceY = Math.Max(Math.Max(offsetY, -offsetY - 1), 0);
        int longDistance = Math.Max(distanceX, distanceY);
        int shortDistance = Math.Min(distanceX, distanceY);
        if (shortDistance == ConversionRadius)
        {
            return -1;
        }

        return StoneCircleLeveler.FirstTick + longDistance * TicksPerRing + Math.Min(shortDistance, 1);
    }

    private void Convert(Person person, Person shaman, int tick)
    {
        person.Type = PersonType.Brave;
        person.Tribe = shaman.Tribe;
        person.Path = null;
        person.Activity = PersonActivity.Standing;
        person.NextActivity = PersonActivity.Standing;
        person.IdleTicks = 0;
        _world.AddEvent(new WorldEvent(WorldEventType.WildmanConverted, person.X, person.Y));

        (int x, int y) = FindFreePlace(person, shaman);
        int prayerTick = tick + MinConvertedPrayerDelay + _random.Next(ConvertedPrayerDelayRange);
        _worshippers.Add(new Worshipper(person, shaman, x, y, prayerTick));
        _movement.WalkTo(person, x, y);
    }

    private (int X, int Y) FindFreePlace(Person person, Person shaman)
    {
        (int X, int Y) nearestPlace = (person.X, person.Y);
        int nearestDistance = int.MaxValue;
        foreach (Cell offset in StoneCircle.WorshipperOffsets)
        {
            (int x, int y) = GetPlace(shaman, offset);
            int distance = Math.Abs(_terrain.GetOffset(person.X, x)) + Math.Abs(_terrain.GetOffset(person.Y, y));
            if (distance < nearestDistance && !IsTaken(x, y))
            {
                nearestDistance = distance;
                nearestPlace = (x, y);
            }
        }

        return nearestPlace;
    }

    private bool IsTaken(int x, int y)
    {
        foreach (Worshipper worshipper in _worshippers)
        {
            if (worshipper.PlaceX == x && worshipper.PlaceY == y)
            {
                return true;
            }
        }

        return false;
    }

    private (int X, int Y) GetPlace(Person shaman, Cell offset)
    {
        return (_terrain.Wrap(shaman.X + offset.X * UnitsPerCell), _terrain.Wrap(shaman.Y + offset.Y * UnitsPerCell));
    }

    private int GetDistance(Person first, Person second)
    {
        return Math.Max(
            Math.Abs(_terrain.GetOffset(first.X, second.X)), Math.Abs(_terrain.GetOffset(first.Y, second.Y)));
    }

    private void Face(Person person, int x, int y)
    {
        int offsetX = _terrain.GetOffset(person.X, x);
        int offsetY = _terrain.GetOffset(person.Y, y);
        if (offsetX != 0 || offsetY != 0)
        {
            person.DirectionX = offsetX;
            person.DirectionY = offsetY;
        }
    }
}
