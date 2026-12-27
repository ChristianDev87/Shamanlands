using Shamanlands.Core.People;

namespace Shamanlands.Game;

/// <summary>The people that are selected by the player. Not part of the simulation.</summary>
public sealed class Selection
{
    private readonly List<Person> _people = new List<Person>();

    /// <summary>Gets the selected people.</summary>
    public IReadOnlyList<Person> People
    {
        get
        {
            return _people;
        }
    }

    /// <summary>Gets or sets the person under the mouse, who would be selected by a click.</summary>
    public Person? HoveredPerson { get; set; }

    /// <summary>Adds people that are not selected yet.</summary>
    public void Add(IReadOnlyList<Person> people)
    {
        foreach (Person person in people)
        {
            if (!_people.Contains(person))
            {
                _people.Add(person);
            }
        }
    }

    /// <summary>Selects nobody.</summary>
    public void Clear()
    {
        _people.Clear();
    }
}
