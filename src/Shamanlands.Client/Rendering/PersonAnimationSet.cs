using Shamanlands.Assets.Sprites;
using Shamanlands.Core.People;

namespace Shamanlands.Client.Rendering;

/// <summary>Loads the animations of the people on a map into a sprite atlas.</summary>
internal sealed class PersonAnimationSet
{
    // Animations of standing people, read from the running original
    private const int StandingWildman = 1;
    private const int StandingFollower = 6;
    private const int StandingPreacher = 21;
    private const int FirstStandingShaman = 53;

    // The original only has the colors of four tribes
    private const int TribeColorCount = 4;

    private readonly SpriteLoader _loader;
    private readonly SpriteAtlasBuilder _atlas;
    private readonly Dictionary<(PersonType Type, int Tribe), PersonAnimation> _animations =
        new Dictionary<(PersonType Type, int Tribe), PersonAnimation>();

    /// <summary>Initializes an empty set.</summary>
    public PersonAnimationSet(SpriteLoader loader, SpriteAtlasBuilder atlas)
    {
        _loader = loader;
        _atlas = atlas;
    }

    /// <summary>Returns the animation of a standing person and loads it if necessary.</summary>
    public PersonAnimation GetStanding(Person person)
    {
        int tribe = Math.Max(person.Tribe, 0) % TribeColorCount;
        if (!_animations.TryGetValue((person.Type, tribe), out PersonAnimation? animation))
        {
            animation = Load(person.Type, tribe);
            _animations.Add((person.Type, tribe), animation);
        }

        return animation;
    }

    private PersonAnimation Load(PersonType type, int tribe)
    {
        int index = GetStandingIndex(type, tribe);
        PersonEquipment equipment = GetEquipment(type);
        int frameCount = _loader.LoadAnimation(index, direction: 0, equipment, tribe).Count;
        int firstCell = -1;
        for (int direction = 0; direction < PersonAnimationParser.DirectionCount; direction++)
        {
            IReadOnlyList<Sprite> images = _loader.LoadAnimation(index, direction, equipment, tribe);
            for (int frame = 0; frame < frameCount; frame++)
            {
                // Some animations have fewer frames in one direction. They keep the last one
                int cell = _atlas.AddPerson(images[Math.Min(frame, images.Count - 1)]);
                if (firstCell < 0)
                {
                    firstCell = cell;
                }
            }
        }

        // Firewarriors stand at half speed in the original
        int ticksPerFrame = 1;
        if (type == PersonType.Firewarrior)
        {
            ticksPerFrame = 2;
        }

        return new PersonAnimation(firstCell, frameCount, ticksPerFrame);
    }

    private static int GetStandingIndex(PersonType type, int tribe)
    {
        switch (type)
        {
            case PersonType.Wildman:
                return StandingWildman;
            case PersonType.Preacher:
                return StandingPreacher;
            case PersonType.Shaman:
                return FirstStandingShaman + tribe;
            default:
                return StandingFollower;
        }
    }

    private static PersonEquipment GetEquipment(PersonType type)
    {
        switch (type)
        {
            case PersonType.Warrior:
                return PersonEquipment.Warrior;
            case PersonType.Firewarrior:
                return PersonEquipment.Firewarrior;
            case PersonType.Spy:
                return PersonEquipment.Spy;
            case PersonType.Preacher:
                return PersonEquipment.Preacher;
            default:
                return PersonEquipment.None;
        }
    }
}
