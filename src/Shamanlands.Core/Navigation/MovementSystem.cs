using Shamanlands.Core.Common;
using Shamanlands.Core.People;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Navigation;

/// <summary>Moves all people by one step per tick.</summary>
internal sealed class MovementSystem
{
    private const int UnitsPerCell = Heightmap.UnitsPerCell;

    // Below this path cost people try to walk straight to their destination
    private const int NearCost = 45;

    // Distance at which a destination is reached
    private const int ArrivalDistance = 90;

    // Ticks without progress after which people are satisfied with their position
    private const int MaxBlockedTicksInGoalCell = 3;
    private const int MaxBlockedTicks = 40;

    // Not even pushed people move further in one tick
    private const int MaxStepLength = 358;
    private const int PushDivisor = 4;

    // People slide twice as fast as they walk
    private const int SlideFactor = 2;

    private const int MinSpeed = 10;

    private readonly WalkableTerrain _terrain;
    private readonly PathFinder _pathFinder;
    private readonly PersonGrid _grid;

    /// <summary>Initializes the system.</summary>
    public MovementSystem(WalkableTerrain terrain)
    {
        _terrain = terrain;
        _pathFinder = new PathFinder(terrain);
        _grid = new PersonGrid(terrain);
    }

    /// <summary>Sends a person to a position. Returns <see langword="false"/> if there is no path.</summary>
    public bool WalkTo(Person person, int x, int y)
    {
        int destinationX = _terrain.Wrap(x);
        int destinationY = _terrain.Wrap(y);
        Cell start = FindExit(WalkableTerrain.GetCell(person.X, person.Y));
        PathField? path = _pathFinder.Find(start, WalkableTerrain.GetCell(destinationX, destinationY));
        if (path is null)
        {
            return false;
        }

        person.Path = path;
        person.DestinationX = destinationX;
        person.DestinationY = destinationY;
        person.BlockedTicks = 0;
        person.Activity = PersonActivity.Walking;
        return true;
    }

    /// <summary>Moves all people. Everybody decides based on the positions at the start of the tick.</summary>
    public void Tick(IReadOnlyList<Person> people)
    {
        foreach (Person person in people)
        {
            person.PreviousX = person.X;
            person.PreviousY = person.Y;
        }

        _grid.Update(people);
        (int X, int Y)[] pushes = new (int X, int Y)[people.Count];
        for (int i = 0; i < people.Count; i++)
        {
            pushes[i] = _grid.GetPush(people[i]);
        }

        for (int i = 0; i < people.Count; i++)
        {
            Move(people[i], pushes[i]);
        }
    }

    private void Move(Person person, (int X, int Y) push)
    {
        Cell cell = WalkableTerrain.GetCell(person.X, person.Y);
        Direction direction = Direction.None;
        int maxDistance = int.MaxValue;
        if (person.Path is not null)
        {
            direction = GetWalkingDirection(person, person.Path, cell, out maxDistance);
        }

        if (person.Path is null && person.Activity == PersonActivity.Walking)
        {
            person.Activity = PersonActivity.Standing;
        }

        int speed = Math.Min(GetSpeed(person, cell, direction), maxDistance);
        Cell slideStep = _terrain.GetSlideStep(cell);
        if (slideStep != new Cell(0, 0) && !_terrain.HasFooting(person.X, person.Y))
        {
            direction = Direction.FromStep(slideStep.X, slideStep.Y);
            speed = WalkSpeed.Get(person) * SlideFactor;
        }

        int stepX = direction.X * speed / Direction.Length + push.X / PushDivisor;
        int stepY = direction.Y * speed / Direction.Length + push.Y / PushDivisor;
        TryMove(person, cell, Math.Clamp(stepX, -MaxStepLength, MaxStepLength), Math.Clamp(stepY, -MaxStepLength, MaxStepLength));
        if (direction != Direction.None)
        {
            person.DirectionX = direction.X;
            person.DirectionY = direction.Y;
            UpdateBlockedTicks(person, speed);
        }
    }

    /// <summary>Moves a person. At obstacles only the free part of the step remains.</summary>
    private void TryMove(Person person, Cell cell, int stepX, int stepY)
    {
        int x = _terrain.Wrap(person.X + stepX);
        int y = _terrain.Wrap(person.Y + stepY);
        if (CanEnter(cell, x, y))
        {
            person.X = x;
            person.Y = y;
        }
        else if (CanEnter(cell, x, person.Y))
        {
            person.X = x;
        }
        else if (CanEnter(cell, person.X, y))
        {
            person.Y = y;
        }
    }

    private bool CanEnter(Cell from, int x, int y)
    {
        Cell to = WalkableTerrain.GetCell(x, y);

        return _terrain.CanStep(from, to) || _terrain.HasFooting(x, y) || (IsTrapped(from) && IsTrapped(to));
    }

    private void UpdateBlockedTicks(Person person, int speed)
    {
        int distance = Math.Abs(_terrain.GetOffset(person.PreviousX, person.X)) +
            Math.Abs(_terrain.GetOffset(person.PreviousY, person.Y));
        if (distance < speed / 3)
        {
            person.BlockedTicks++;
        }
        else if (person.BlockedTicks > 0)
        {
            person.BlockedTicks--;
        }
    }

    /// <summary>
    /// Returns the direction to the destination. Clears the path of the person when the walk is over.
    /// </summary>
    private Direction GetWalkingDirection(Person person, PathField path, Cell cell, out int maxDistance)
    {
        maxDistance = int.MaxValue;
        if (IsTrapped(cell))
        {
            return GetDirectionToCenter(person, FindExit(cell));
        }

        Cell step = FindBestStep(path, person, cell);
        bool isInLastCell = step == new Cell(0, 0);
        bool isNear = path.GetCost(cell) < NearCost;
        if (isNear && (isInLastCell ||
            _terrain.IsLineClear(person.X, person.Y, person.DestinationX, person.DestinationY)))
        {
            return GetDirectionToDestination(person, isInLastCell, out maxDistance);
        }

        if (isInLastCell)
        {
            person.Path = null;
            return Direction.None;
        }

        if (IsNextToSlope(cell))
        {
            // From center to center, because people would slide down if they touched the slope
            return GetDirectionToCenter(person, cell + step);
        }

        return Direction.FromStep(step.X, step.Y);
    }

    private Direction GetDirectionToDestination(Person person, bool isInLastCell, out int maxDistance)
    {
        int offsetX = _terrain.GetOffset(person.X, person.DestinationX);
        int offsetY = _terrain.GetOffset(person.Y, person.DestinationY);
        maxDistance = (int)IntMath.Sqrt((long)offsetX * offsetX + (long)offsetY * offsetY);
        int maxBlockedTicks = MaxBlockedTicks;
        if (isInLastCell)
        {
            maxBlockedTicks = MaxBlockedTicksInGoalCell;
        }

        if (maxDistance < ArrivalDistance || person.BlockedTicks > maxBlockedTicks)
        {
            person.Path = null;
            return Direction.None;
        }

        return Direction.FromOffset(offsetX, offsetY);
    }

    private Direction GetDirectionToCenter(Person person, Cell cell)
    {
        int x = _terrain.Wrap(cell.X * UnitsPerCell + UnitsPerCell / 2);
        int y = _terrain.Wrap(cell.Y * UnitsPerCell + UnitsPerCell / 2);
        return Direction.FromOffset(_terrain.GetOffset(person.X, x), _terrain.GetOffset(person.Y, y));
    }

    /// <summary>Returns the step that leads to the goal in the shortest time, or (0, 0) if there is none.</summary>
    private Cell FindBestStep(PathField path, Person person, Cell cell)
    {
        // Somebody in the only firm quarter of a steep cell can leave it only across its two outer sides
        bool isInQuarter = !_terrain.HasFooting(cell) && _terrain.HasFooting(person.X, person.Y);
        int currentCost = path.GetCost(cell);
        if (isInQuarter)
        {
            currentCost = PathField.Unreachable;
        }

        Cell bestStep = new Cell(0, 0);
        int bestCost = PathField.Unreachable;
        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                Cell step = new Cell(x, y);
                int cost = path.GetCost(cell + step);
                if (cost >= currentCost || !CanTake(cell, step) || (isInQuarter && !LeavesQuarter(person, step)))
                {
                    continue;
                }

                int stepCost = _pathFinder.GetStepCost(cell, step);
                if (stepCost != PathField.Unreachable)
                {
                    cost += stepCost;
                }

                if (cost < bestCost)
                {
                    bestCost = cost;
                    bestStep = step;
                }
            }
        }

        return bestStep;
    }

    private bool CanTake(Cell cell, Cell step)
    {
        bool isDiagonal = step.X != 0 && step.Y != 0;
        return _terrain.CanStep(cell, cell + step) && (!isDiagonal || _terrain.CanStepDiagonally(cell, step));
    }

    private static bool LeavesQuarter(Person person, Cell step)
    {
        int sideX = -1;
        int sideY = -1;
        if (person.X % UnitsPerCell >= UnitsPerCell / 2)
        {
            sideX = 1;
        }

        if (person.Y % UnitsPerCell >= UnitsPerCell / 2)
        {
            sideY = 1;
        }

        return step == new Cell(sideX, 0) || step == new Cell(0, sideY);
    }

    private bool IsNextToSlope(Cell cell)
    {
        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                Cell neighbor = cell + new Cell(x, y);
                if (_terrain.IsFree(neighbor) && !_terrain.HasFooting(neighbor))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private int GetSpeed(Person person, Cell cell, Direction direction)
    {
        int speed = WalkSpeed.Get(person);
        int slope = _terrain.GetSlope(cell, direction.X, direction.Y);
        return Math.Max(speed * (WalkableTerrain.SlopeLimit - slope) / WalkableTerrain.SlopeLimit, MinSpeed);
    }

    /// <summary>
    /// Returns whether people only leave the cell. Some of the original levels start with people inside of buildings or
    /// in shallow water.
    /// </summary>
    private bool IsTrapped(Cell cell)
    {
        return _terrain.IsOccupied(cell) || !_terrain.Heightmap.IsLand(cell);
    }

    /// <summary>Returns the cell itself or, if people can only leave it, the nearest cell with footing.</summary>
    private Cell FindExit(Cell cell)
    {
        const int Radius = 5;
        if (!IsTrapped(cell))
        {
            return cell;
        }

        Cell nearest = cell;
        int nearestDistance = int.MaxValue;
        for (int y = -Radius; y <= Radius; y++)
        {
            for (int x = -Radius; x <= Radius; x++)
            {
                int distance = x * x + y * y;
                if (distance < nearestDistance && _terrain.HasFooting(cell + new Cell(x, y)))
                {
                    nearestDistance = distance;
                    nearest = cell + new Cell(x, y);
                }
            }
        }

        return nearest;
    }
}
