using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.People;

/// <summary>A person at the start of a level.</summary>
public sealed class Person
{
    /// <summary>Tribe of people that belong to nobody.</summary>
    public const int NoTribe = -1;

    /// <summary>Units of <see cref="Heading"/> per turn.</summary>
    public const int HeadingUnitsPerTurn = 2048;

    /// <summary>Initializes the person.</summary>
    public Person(PersonType type, int tribe, int x, int y, int heading)
    {
        Type = type;
        Tribe = tribe;
        X = x;
        Y = y;
        Heading = heading;
    }

    /// <summary>Gets the type.</summary>
    public PersonType Type { get; }

    /// <summary>Gets the tribe index or <see cref="NoTribe"/>.</summary>
    public int Tribe { get; }

    /// <summary>Gets the X position in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int X { get; }

    /// <summary>Gets the Y position in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int Y { get; }

    /// <summary>Gets the clockwise angle from north in <see cref="HeadingUnitsPerTurn"/>.</summary>
    public int Heading { get; }
}
