using Shamanlands.Core.People;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Navigation;

/// <summary>Sends groups to a common destination. All members share one path and stand around the destination.</summary>
internal sealed class GroupMovement
{
    // Slightly more than the space that a person claims
    private const int PlaceDistance = 560;

    // Measured in the original: people go to the cell next to an unreachable destination, but not further
    private const int MaxDetour = 1;

    // The edge of the largest building is this far away
    private const int MaxDetourAtBuilding = 5;

    private readonly WalkableTerrain _terrain;
    private readonly PathFinder _pathFinder;

    /// <summary>Initializes the group movement.</summary>
    public GroupMovement(WalkableTerrain terrain)
    {
        _terrain = terrain;
        _pathFinder = new PathFinder(terrain);
    }

    /// <summary>Sends people to a position. Those who cannot reach it stay and refuse.</summary>
    public void WalkTo(List<Person> group, int x, int y)
    {
        if (group.Count == 0)
        {
            return;
        }

        int centerX = _terrain.Wrap(x);
        int centerY = _terrain.Wrap(y);
        Cell clickedCell = WalkableTerrain.GetCell(centerX, centerY);
        List<Cell> starts = GetStarts(group);
        PathField? path = FindPath(starts, clickedCell, out Cell goal);
        if (path is null)
        {
            Refuse(group);
            return;
        }

        if (goal != clickedCell)
        {
            centerX = goal.X * Heightmap.UnitsPerCell + Heightmap.UnitsPerCell / 2;
            centerY = goal.Y * Heightmap.UnitsPerCell + Heightmap.UnitsPerCell / 2;
        }

        Start(group, path, centerX, centerY);
    }

    private List<Cell> GetStarts(List<Person> group)
    {
        List<Cell> starts = new List<Cell>();
        foreach (Person person in group)
        {
            starts.Add(_terrain.FindExit(WalkableTerrain.GetCell(person.X, person.Y)));
        }

        return starts;
    }

    /// <summary>Finds the path to a cell or, if nobody can reach it, to the nearest reachable cell next to it.</summary>
    private PathField? FindPath(List<Cell> starts, Cell clickedCell, out Cell goal)
    {
        List<PathField> failedPaths = new List<PathField>();
        foreach (Cell candidate in GetCandidates(clickedCell))
        {
            goal = candidate;
            if (IsKnownAsUnreachable(failedPaths, candidate))
            {
                continue;
            }

            PathField? path = _pathFinder.Find(starts, candidate);
            if (path is null)
            {
                continue;
            }

            if (IsReachable(path, starts))
            {
                return path;
            }

            failedPaths.Add(path);
        }

        goal = clickedCell;
        return null;
    }

    /// <summary>Returns the cells around a destination, the nearest first.</summary>
    private List<Cell> GetCandidates(Cell center)
    {
        int radius = MaxDetour;
        if (_terrain.IsOccupied(center))
        {
            radius = MaxDetourAtBuilding;
        }

        List<Cell> candidates = new List<Cell>();
        for (int distance = 0; distance <= 2 * radius * radius; distance++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    if (x * x + y * y == distance)
                    {
                        candidates.Add(_terrain.Wrap(center + new Cell(x, y)));
                    }
                }
            }
        }

        return candidates;
    }

    /// <summary>
    /// Returns whether a failed search already answers the question: who reaches the candidate would also have reached
    /// the earlier goal.
    /// </summary>
    private static bool IsKnownAsUnreachable(List<PathField> failedPaths, Cell candidate)
    {
        foreach (PathField path in failedPaths)
        {
            if (path.GetCost(candidate) != PathField.Unreachable)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsReachable(PathField path, List<Cell> starts)
    {
        foreach (Cell start in starts)
        {
            if (path.GetCost(start) != PathField.Unreachable)
            {
                return true;
            }
        }

        return false;
    }

    private void Start(List<Person> group, PathField path, int centerX, int centerY)
    {
        // The nearest people get the inner places, so that nobody has to pass those who already stand
        List<(long Distance, Person Person)> members = new List<(long Distance, Person Person)>();
        foreach (Person person in group)
        {
            long offsetX = _terrain.GetOffset(person.X, centerX);
            long offsetY = _terrain.GetOffset(person.Y, centerY);
            members.Add((offsetX * offsetX + offsetY * offsetY, person));
        }

        members.Sort(CompareMembers);
        List<(int X, int Y)> places = GetPlaces(path, centerX, centerY, members.Count);
        int placeIndex = 0;
        foreach ((long _, Person person) in members)
        {
            if (path.GetCost(_terrain.FindExit(WalkableTerrain.GetCell(person.X, person.Y))) == PathField.Unreachable)
            {
                Refuse(person);
                continue;
            }

            (int x, int y) = places[placeIndex % places.Count];
            MovementSystem.Start(person, path, x, y);
            placeIndex++;
        }
    }

    private static int CompareMembers((long Distance, Person Person) first, (long Distance, Person Person) second)
    {
        int result = first.Distance.CompareTo(second.Distance);
        if (result == 0)
        {
            result = first.Person.Id.CompareTo(second.Person.Id);
        }

        return result;
    }

    /// <summary>Returns places in square rings around the center. Places behind obstacles are left out.</summary>
    private List<(int X, int Y)> GetPlaces(PathField path, int centerX, int centerY, int count)
    {
        const int MaxRadius = 8;
        List<(int X, int Y)> places = new List<(int X, int Y)> { (centerX, centerY) };
        for (int radius = 1; radius <= MaxRadius && places.Count < count; radius++)
        {
            for (int row = -radius; row <= radius; row++)
            {
                for (int column = -radius; column <= radius; column++)
                {
                    int x = _terrain.Wrap(centerX + column * PlaceDistance);
                    int y = _terrain.Wrap(centerY + row * PlaceDistance);
                    bool isInRing = Math.Max(Math.Abs(column), Math.Abs(row)) == radius;
                    if (isInRing && CanStandAt(path, x, y) && _terrain.IsLineClear(centerX, centerY, x, y))
                    {
                        places.Add((x, y));
                    }
                }
            }
        }

        return places;
    }

    private bool CanStandAt(PathField path, int x, int y)
    {
        Cell cell = WalkableTerrain.GetCell(x, y);
        return _terrain.HasFooting(cell) && path.GetCost(cell) < MovementSystem.NearCost;
    }

    private static void Refuse(List<Person> group)
    {
        foreach (Person person in group)
        {
            Refuse(person);
        }
    }

    private static void Refuse(Person person)
    {
        person.Path = null;
        person.Activity = PersonActivity.Refusing;
    }
}
