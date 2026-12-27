using Godot;
using Shamanlands.Client.Cameras;
using Shamanlands.Core.People;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Controls;

/// <summary>Finds the people of the player at positions on the screen.</summary>
internal sealed class PersonPicker
{
    // Middle of the body above the ground and half of its size, in cells
    private const float BodyCenter = 0.3f;
    private const float BodyHalfWidth = 0.32f;
    private const float BodyHalfHeight = 0.45f;

    // Of somebody behind a hill at least the head must be visible
    private const float HeadHeight = 0.5f;

    private readonly WorldProjection _projection;
    private readonly IReadOnlyList<Person> _people;
    private readonly int _tribe;

    /// <summary>Initializes the picker for the people of a tribe.</summary>
    public PersonPicker(WorldProjection projection, IReadOnlyList<Person> people, int tribe)
    {
        _projection = projection;
        _people = people;
        _tribe = tribe;
    }

    /// <summary>Returns the person at a point of the screen, or <see langword="null"/>.</summary>
    public Person? FindAt(Vector2 screenPosition)
    {
        Person? nearestPerson = null;
        float smallestDistance = 1;
        foreach (Person person in FindOwnPeople())
        {
            ScreenPoint? center = _projection.Project(GetMapPosition(person), BodyCenter);
            if (center is null)
            {
                continue;
            }

            Vector2 offset = (screenPosition - center.Position) / center.PixelsPerCell;
            float distance = (offset / new Vector2(BodyHalfWidth, BodyHalfHeight)).LengthSquared();
            if (distance < smallestDistance && IsVisible(person))
            {
                smallestDistance = distance;
                nearestPerson = person;
            }
        }

        return nearestPerson;
    }

    /// <summary>Returns the visible people inside a rectangle on the screen.</summary>
    public List<Person> FindInside(Rect2 screenArea)
    {
        List<Person> people = new List<Person>();
        foreach (Person person in FindOwnPeople())
        {
            ScreenPoint? center = _projection.Project(GetMapPosition(person), BodyCenter);
            if (center is not null && screenArea.HasPoint(center.Position) && IsVisible(person))
            {
                people.Add(person);
            }
        }

        return people;
    }

    /// <summary>Returns the people inside an area on the ground.</summary>
    public List<Person> FindInside(GroundArea area)
    {
        List<Person> people = new List<Person>();
        foreach (Person person in FindOwnPeople())
        {
            if (area.Contains(GetMapPosition(person)))
            {
                people.Add(person);
            }
        }

        return people;
    }

    private List<Person> FindOwnPeople()
    {
        List<Person> people = new List<Person>();
        foreach (Person person in _people)
        {
            if (person.Tribe == _tribe)
            {
                people.Add(person);
            }
        }

        return people;
    }

    private bool IsVisible(Person person)
    {
        return _projection.IsVisible(GetMapPosition(person), HeadHeight);
    }

    private static Vector2 GetMapPosition(Person person)
    {
        return new Vector2(person.X, person.Y) / Heightmap.UnitsPerCell;
    }
}
