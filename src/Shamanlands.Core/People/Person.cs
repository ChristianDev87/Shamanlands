using Shamanlands.Core.Navigation;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.People;

/// <summary>A person in the simulation.</summary>
public sealed class Person
{
    /// <summary>Tribe of people that belong to nobody.</summary>
    public const int NoTribe = -1;

    /// <summary>Initializes the person.</summary>
    internal Person(int id, PersonPlacement placement)
    {
        Id = id;
        Type = placement.Type;
        Tribe = placement.Tribe;
        X = placement.X;
        Y = placement.Y;
        PreviousX = X;
        PreviousY = Y;
        HomeX = X;
        HomeY = Y;
        DirectionX = placement.DirectionX;
        DirectionY = placement.DirectionY;
    }

    /// <summary>Gets the number that identifies the person.</summary>
    public int Id { get; }

    /// <summary>Gets the type.</summary>
    public PersonType Type { get; internal set; }

    /// <summary>Gets the tribe index or <see cref="NoTribe"/>.</summary>
    public int Tribe { get; internal set; }

    /// <summary>Gets the X position in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int X { get; internal set; }

    /// <summary>Gets the Y position in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int Y { get; internal set; }

    /// <summary>Gets the X position before the last tick, for interpolation.</summary>
    public int PreviousX { get; internal set; }

    /// <summary>Gets the Y position before the last tick, for interpolation.</summary>
    public int PreviousY { get; internal set; }

    /// <summary>Gets the eastward part of the viewing direction. Only the ratio of both parts matters.</summary>
    public int DirectionX { get; internal set; }

    /// <summary>Gets the southward part of the viewing direction.</summary>
    public int DirectionY { get; internal set; }

    /// <summary>Gets what the person is doing.</summary>
    public PersonActivity Activity { get; internal set; }

    /// <summary>Gets or sets the path to the destination, or <see langword="null"/> while not walking.</summary>
    internal PathField? Path { get; set; }

    /// <summary>Gets or sets the X position at which the walk ends.</summary>
    internal int DestinationX { get; set; }

    /// <summary>Gets or sets the Y position at which the walk ends.</summary>
    internal int DestinationY { get; set; }

    /// <summary>Gets or sets a counter that rises while the person makes no progress and falls again otherwise.</summary>
    internal int BlockedTicks { get; set; }

    /// <summary>Gets or sets the smallest distance to the destination so far.</summary>
    internal int ClosestDistance { get; set; }

    /// <summary>Gets or sets the ticks near the destination in which the person did not get closer.</summary>
    internal int TicksWithoutProgress { get; set; }

    /// <summary>Gets or sets the ticks until the current pastime ends.</summary>
    internal int IdleTicks { get; set; }

    /// <summary>Gets or sets what the person does after the current walk.</summary>
    internal PersonActivity NextActivity { get; set; }

    /// <summary>Gets or sets the X position around which a wildman stays.</summary>
    internal int HomeX { get; set; }

    /// <summary>Gets or sets the Y position around which a wildman stays.</summary>
    internal int HomeY { get; set; }
}
