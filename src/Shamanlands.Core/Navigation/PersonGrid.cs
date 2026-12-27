using Shamanlands.Core.Common;
using Shamanlands.Core.People;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Navigation;

/// <summary>Finds people who stand close to each other. Each square covers two by two cells.</summary>
internal sealed class PersonGrid
{
    private const int SquareSize = 2 * Heightmap.UnitsPerCell;

    // People who are closer than this push each other aside
    private const int PersonalSpace = 460;
    private const int MinDistance = 20;

    private readonly WalkableTerrain _terrain;
    private readonly int _squaresPerSide;
    private readonly List<Person>[] _squares;

    /// <summary>Initializes an empty grid.</summary>
    public PersonGrid(WalkableTerrain terrain)
    {
        _terrain = terrain;
        _squaresPerSide = terrain.MapWidth / SquareSize;
        _squares = new List<Person>[_squaresPerSide * _squaresPerSide];
        for (int i = 0; i < _squares.Length; i++)
        {
            _squares[i] = new List<Person>();
        }
    }

    /// <summary>Sorts all people into the squares.</summary>
    public void Update(IReadOnlyList<Person> people)
    {
        foreach (List<Person> square in _squares)
        {
            square.Clear();
        }

        foreach (Person person in people)
        {
            GetSquare(person.X / SquareSize, person.Y / SquareSize).Add(person);
        }
    }

    /// <summary>Returns how far the neighbors push a person, as an offset on the map.</summary>
    public (int X, int Y) GetPush(Person person)
    {
        int pushX = 0;
        int pushY = 0;
        for (int row = -1; row <= 1; row++)
        {
            for (int column = -1; column <= 1; column++)
            {
                foreach (Person neighbor in GetSquare(person.X / SquareSize + column, person.Y / SquareSize + row))
                {
                    // Somebody who stands around is not moved by people who walk past
                    if (neighbor != person && (person.Path is not null || neighbor.Path is null))
                    {
                        (int x, int y) = GetPush(person, neighbor);
                        pushX += x;
                        pushY += y;
                    }
                }
            }
        }

        return (pushX, pushY);
    }

    private (int X, int Y) GetPush(Person person, Person neighbor)
    {
        int offsetX = _terrain.GetOffset(neighbor.PreviousX, person.PreviousX);
        int offsetY = _terrain.GetOffset(neighbor.PreviousY, person.PreviousY);
        if (Math.Abs(offsetX) >= PersonalSpace || Math.Abs(offsetY) >= PersonalSpace)
        {
            return (0, 0);
        }

        int distance = (int)IntMath.Sqrt(offsetX * offsetX + offsetY * offsetY);
        if (distance >= PersonalSpace)
        {
            return (0, 0);
        }

        if (offsetX == 0 && offsetY == 0)
        {
            // Two people at the same position move apart to the left and to the right
            offsetX = Math.Sign(neighbor.Id - person.Id) * MinDistance;
        }

        distance = Math.Max(distance, MinDistance);
        int pushX = offsetX * (PersonalSpace - distance) / distance;
        int pushY = offsetY * (PersonalSpace - distance) / distance;
        if (person.Path is not null && neighbor.Path is null)
        {
            return RemoveBackwardPart(person, pushX, pushY);
        }

        return (pushX, pushY);
    }

    /// <summary>Walking people pass somebody who stands around at the side instead of being pushed back.</summary>
    private static (int X, int Y) RemoveBackwardPart(Person person, int pushX, int pushY)
    {
        long directionX = person.DirectionX;
        long directionY = person.DirectionY;
        long along = pushX * directionX + pushY * directionY;
        long lengthSquared = directionX * directionX + directionY * directionY;
        if (along >= 0 || lengthSquared == 0)
        {
            return (pushX, pushY);
        }

        return ((int)(pushX - along * directionX / lengthSquared), (int)(pushY - along * directionY / lengthSquared));
    }

    private List<Person> GetSquare(int column, int row)
    {
        int mask = _squaresPerSide - 1;
        return _squares[(row & mask) * _squaresPerSide + (column & mask)];
    }
}
