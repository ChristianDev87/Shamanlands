using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.People;

/// <summary>A person at the start of a level.</summary>
public sealed class PersonPlacement
{
    /// <summary>Initializes the placement.</summary>
    public PersonPlacement(PersonType type, int tribe, int x, int y, int directionX, int directionY)
    {
        Type = type;
        Tribe = tribe;
        X = x;
        Y = y;
        DirectionX = directionX;
        DirectionY = directionY;
    }

    /// <summary>Gets the type.</summary>
    public PersonType Type { get; }

    /// <summary>Gets the tribe index or <see cref="Person.NoTribe"/>.</summary>
    public int Tribe { get; }

    /// <summary>Gets the X position in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int X { get; }

    /// <summary>Gets the Y position in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int Y { get; }

    /// <summary>Gets the eastward part of the viewing direction. Only the ratio of both parts matters.</summary>
    public int DirectionX { get; }

    /// <summary>Gets the southward part of the viewing direction.</summary>
    public int DirectionY { get; }
}
