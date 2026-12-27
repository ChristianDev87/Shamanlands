using Shamanlands.Assets;
using Shamanlands.Assets.Levels;
using Shamanlands.Core.Common;
using Shamanlands.Core.People;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Game;

/// <summary>Creates people from the objects of an original level.</summary>
public sealed class PersonFactory
{
    private const int PositionScale = Heightmap.UnitsPerCell / LevelMap.PositionUnitsPerCell;
    private const int TribeCount = 4;

    private readonly DeterministicRandom _random;

    /// <summary>Initializes the factory.</summary>
    /// <param name="random">Selects the heading, which is not part of the level files.</param>
    public PersonFactory(DeterministicRandom random)
    {
        _random = random;
    }

    /// <summary>Creates a person.</summary>
    /// <exception cref="AssetException">The person type is unknown.</exception>
    public Person Create(PersonSpawn spawn)
    {
        int tribe = spawn.Tribe;
        if (tribe >= TribeCount)
        {
            tribe = Person.NoTribe;
        }

        int heading = _random.Next(Person.HeadingUnitsPerTurn);
        return new Person(
            GetPersonType(spawn.Model), tribe, spawn.X * PositionScale, spawn.Y * PositionScale, heading);
    }

    // The numbers are the M_PERSON constants of the original
    private static PersonType GetPersonType(int model)
    {
        switch (model)
        {
            case 1:
                return PersonType.Wildman;
            case 2:
                return PersonType.Brave;
            case 3:
                return PersonType.Warrior;
            case 4:
                return PersonType.Preacher;
            case 5:
                return PersonType.Spy;
            case 6:
                return PersonType.Firewarrior;
            case PersonSpawn.ShamanModel:
                return PersonType.Shaman;
            default:
                throw new AssetException("levels", $"Unknown person {model}.");
        }
    }
}
