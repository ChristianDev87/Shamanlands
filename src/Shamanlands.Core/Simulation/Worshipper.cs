using Shamanlands.Core.People;

namespace Shamanlands.Core.Simulation;

/// <summary>Somebody who is going to pray at a stone circle.</summary>
internal sealed class Worshipper
{
    /// <summary>Initializes the worshipper.</summary>
    public Worshipper(Person person, Person shaman, int placeX, int placeY, int prayerTick)
    {
        Person = person;
        Shaman = shaman;
        PlaceX = placeX;
        PlaceY = placeY;
        PrayerTick = prayerTick;
    }

    /// <summary>Gets the person.</summary>
    public Person Person { get; }

    /// <summary>Gets the shaman towards whom the person prays.</summary>
    public Person Shaman { get; }

    /// <summary>Gets the X position of the place at the circle.</summary>
    public int PlaceX { get; }

    /// <summary>Gets the Y position of the place at the circle.</summary>
    public int PlaceY { get; }

    /// <summary>Gets the first tick in which the person can kneel down.</summary>
    public int PrayerTick { get; }

    /// <summary>Gets or sets whether the person has knelt down.</summary>
    public bool IsPraying { get; set; }
}
