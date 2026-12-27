using Shamanlands.Core.Common;
using Shamanlands.Core.Navigation;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.People;

/// <summary>
/// Lets wildmen stroll around, drink and eat. Durations and distances were measured in the original.
/// </summary>
internal sealed class WildmanBehavior
{
    private const int UnitsPerCell = Heightmap.UnitsPerCell;

    private const int MinPause = 80;
    private const int PauseRange = 36;
    private const int MinLongPause = 100;
    private const int LongPauseRange = 280;
    private const int ScoopingTicks = 25;
    private const int DrinkingTicks = 18;
    private const int EatingTicks = 77;

    // Chances in percent, added up. Otherwise a wildman takes a stroll
    private const int DrinkChance = 25;
    private const int EatChance = 40;
    private const int LongPauseChance = 55;

    private const int StrollDistance = 3 * UnitsPerCell;
    private const int ShoreRadius = 8;
    private const int TreeDistance = 9 * UnitsPerCell;

    private readonly WalkableTerrain _terrain;
    private readonly IReadOnlyList<Tree> _trees;
    private readonly MovementSystem _movement;
    private readonly DeterministicRandom _random;

    /// <summary>Initializes the behavior.</summary>
    public WildmanBehavior(
        WalkableTerrain terrain, IReadOnlyList<Tree> trees, MovementSystem movement, DeterministicRandom random)
    {
        _terrain = terrain;
        _trees = trees;
        _movement = movement;
        _random = random;
    }

    /// <summary>Prepares a wildman, so that not all of them start to walk at the same time.</summary>
    public void Initialize(Person person)
    {
        person.IdleTicks = _random.Next(MinPause + PauseRange);
    }

    /// <summary>Updates a wildman by one tick.</summary>
    public void Tick(Person person)
    {
        if (person.Path is not null)
        {
            return;
        }

        if (person.NextActivity != PersonActivity.Standing)
        {
            StartNextActivity(person);
        }
        else if (person.IdleTicks > 1)
        {
            person.IdleTicks--;
        }
        else if (person.Activity == PersonActivity.ScoopingWater)
        {
            person.Activity = PersonActivity.Drinking;
            person.IdleTicks = DrinkingTicks;
        }
        else if (person.Activity != PersonActivity.Standing)
        {
            Pause(person);
        }
        else
        {
            ChooseActivity(person);
        }
    }

    private void StartNextActivity(Person person)
    {
        person.Activity = person.NextActivity;
        person.NextActivity = PersonActivity.Standing;
        person.IdleTicks = EatingTicks;
        if (person.Activity == PersonActivity.ScoopingWater)
        {
            person.IdleTicks = ScoopingTicks;
            FaceWater(person);
        }
        else if (FindNearestTree(person) is Tree tree)
        {
            person.DirectionX = _terrain.GetOffset(person.X, GetCenter(tree.Cell.X));
            person.DirectionY = _terrain.GetOffset(person.Y, GetCenter(tree.Cell.Y));
        }
    }

    private void Pause(Person person)
    {
        person.Activity = PersonActivity.Standing;
        person.IdleTicks = MinPause + _random.Next(PauseRange);
    }

    private void ChooseActivity(Person person)
    {
        int chance = _random.Next(100);
        bool hasStarted = false;
        if (chance < DrinkChance)
        {
            hasStarted = TryGoDrinking(person);
        }
        else if (chance < EatChance)
        {
            hasStarted = TryGoEating(person);
        }
        else if (chance < LongPauseChance)
        {
            person.IdleTicks = MinLongPause + _random.Next(LongPauseRange);
            hasStarted = true;
        }

        if (!hasStarted)
        {
            Stroll(person);
        }
    }

    private void Stroll(Person person)
    {
        // The next pause starts after the walk, or at once if there is no path
        person.IdleTicks = MinPause + _random.Next(PauseRange);
        int x = _terrain.Wrap(person.HomeX + _random.Next(2 * StrollDistance) - StrollDistance);
        int y = _terrain.Wrap(person.HomeY + _random.Next(2 * StrollDistance) - StrollDistance);
        if (_terrain.HasFooting(WalkableTerrain.GetCell(x, y)))
        {
            _movement.WalkTo(person, x, y);
        }
    }

    private bool TryGoDrinking(Person person)
    {
        if (!TryFindShore(WalkableTerrain.GetCell(person.X, person.Y), out Cell shore) ||
            !_movement.WalkTo(person, GetCenter(shore.X), GetCenter(shore.Y)))
        {
            return false;
        }

        person.NextActivity = PersonActivity.ScoopingWater;
        return true;
    }

    private bool TryGoEating(Person person)
    {
        if (FindNearestTree(person) is not Tree tree)
        {
            return false;
        }

        // Next to the trunk, on the side from which the wildman comes
        int treeX = GetCenter(tree.Cell.X);
        int treeY = GetCenter(tree.Cell.Y);
        int x = treeX + Math.Sign(_terrain.GetOffset(treeX, person.X)) * UnitsPerCell * 2 / 3;
        int y = treeY + Math.Sign(_terrain.GetOffset(treeY, person.Y)) * UnitsPerCell / 3;
        if (!_movement.WalkTo(person, x, y))
        {
            return false;
        }

        person.NextActivity = PersonActivity.Eating;
        return true;
    }

    private Tree? FindNearestTree(Person person)
    {
        Tree? nearest = null;
        int nearestDistance = TreeDistance;
        foreach (Tree tree in _trees)
        {
            int distance = Math.Max(
                Math.Abs(_terrain.GetOffset(person.X, GetCenter(tree.Cell.X))),
                Math.Abs(_terrain.GetOffset(person.Y, GetCenter(tree.Cell.Y))));
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = tree;
            }
        }

        return nearest;
    }

    private bool TryFindShore(Cell center, out Cell shore)
    {
        shore = center;
        int nearestDistance = int.MaxValue;
        for (int y = -ShoreRadius; y <= ShoreRadius; y++)
        {
            for (int x = -ShoreRadius; x <= ShoreRadius; x++)
            {
                Cell cell = center + new Cell(x, y);
                int distance = x * x + y * y;
                if (distance < nearestDistance && _terrain.HasFooting(cell) && FindWater(cell) != new Cell(0, 0))
                {
                    nearestDistance = distance;
                    shore = cell;
                }
            }
        }

        return nearestDistance != int.MaxValue;
    }

    /// <summary>Returns the step to an adjacent cell with water, or (0, 0) if there is none.</summary>
    private Cell FindWater(Cell cell)
    {
        Cell[] steps = { new Cell(1, 0), new Cell(-1, 0), new Cell(0, 1), new Cell(0, -1) };
        foreach (Cell step in steps)
        {
            if (!_terrain.Heightmap.IsLand(cell + step))
            {
                return step;
            }
        }

        return new Cell(0, 0);
    }

    private void FaceWater(Person person)
    {
        Cell step = FindWater(WalkableTerrain.GetCell(person.X, person.Y));
        if (step != new Cell(0, 0))
        {
            person.DirectionX = step.X;
            person.DirectionY = step.Y;
        }
    }

    private int GetCenter(int cellCoordinate)
    {
        return _terrain.Wrap(cellCoordinate * UnitsPerCell + UnitsPerCell / 2);
    }
}
