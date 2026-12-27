using Shamanlands.Assets.Sprites;
using Shamanlands.Core.People;

namespace Shamanlands.Client.Rendering;

/// <summary>Loads the animations of the people on a map into a sprite atlas.</summary>
internal sealed class PersonAnimationSet
{
    // Animations, read from the running original
    private const int WildmanWalking = 0;
    private const int WildmanStanding = 1;
    private const int WildmanEating = 2;
    private const int WildmanDrinking = 3;
    private const int WildmanScoopingWater = 4;
    private const int FollowerWalking = 5;
    private const int FollowerStanding = 6;
    private const int FollowerPraying = 8;
    private const int FollowerRefusing = 12;
    private const int PreacherStanding = 21;
    private const int FirstShamanStanding = 53;
    private const int FirstShamanSummoning = 65;
    private const int FirstShamanWalking = 77;

    // People who refuse keep this frame, with both arms up
    private const int RefusingFrame = 1;

    // The original only has the colors of four tribes
    private const int TribeColorCount = 4;

    private readonly SpriteLoader _loader;
    private readonly SpriteAtlasBuilder _atlas;
    private readonly Dictionary<(PersonType Type, int Tribe, PersonActivity Activity), PersonAnimation> _animations =
        new Dictionary<(PersonType Type, int Tribe, PersonActivity Activity), PersonAnimation>();

    /// <summary>Initializes an empty set.</summary>
    public PersonAnimationSet(SpriteLoader loader, SpriteAtlasBuilder atlas)
    {
        _loader = loader;
        _atlas = atlas;
    }

    /// <summary>Loads all animations of a type of person into the atlas.</summary>
    public void Load(PersonType type, int tribe)
    {
        tribe = GetTribeColor(tribe);
        foreach (PersonActivity activity in Enum.GetValues<PersonActivity>())
        {
            if (!_animations.ContainsKey((type, tribe, activity)))
            {
                _animations.Add((type, tribe, activity), Load(type, tribe, activity));
            }
        }
    }

    /// <summary>Returns the current animation of a person.</summary>
    public PersonAnimation Get(Person person)
    {
        return _animations[(person.Type, GetTribeColor(person.Tribe), person.Activity)];
    }

    private static int GetTribeColor(int tribe)
    {
        return Math.Max(tribe, 0) % TribeColorCount;
    }

    private PersonAnimation Load(PersonType type, int tribe, PersonActivity activity)
    {
        int index = GetAnimationIndex(type, tribe, activity);
        PersonEquipment equipment = GetEquipment(type);
        int firstFrame = 0;
        int frameCount = _loader.LoadAnimation(index, direction: 0, equipment, tribe).Count;
        if (index == FollowerRefusing)
        {
            firstFrame = RefusingFrame;
            frameCount = 1;
        }

        int firstCell = -1;
        for (int direction = 0; direction < PersonAnimationParser.DirectionCount; direction++)
        {
            IReadOnlyList<AnimationFrame> frames = _loader.LoadAnimation(index, direction, equipment, tribe);
            for (int frame = 0; frame < frameCount; frame++)
            {
                // Some animations have fewer frames in one direction. They keep the last one
                int cell = _atlas.AddPerson(frames[Math.Min(firstFrame + frame, frames.Count - 1)]);
                if (firstCell < 0)
                {
                    firstCell = cell;
                }
            }
        }

        // Firewarriors stand and walk at half speed in the original, everybody prays at half speed
        int ticksPerFrame = 1;
        if (type == PersonType.Firewarrior || activity == PersonActivity.Praying)
        {
            ticksPerFrame = 2;
        }

        return new PersonAnimation(firstCell, frameCount, ticksPerFrame);
    }

    private static int GetAnimationIndex(PersonType type, int tribe, PersonActivity activity)
    {
        if (type == PersonType.Wildman)
        {
            return GetWildmanAnimationIndex(activity);
        }

        bool isWalking = activity == PersonActivity.Walking;
        switch (type)
        {
            case PersonType.Shaman when activity == PersonActivity.Summoning:
                return FirstShamanSummoning + tribe;
            case PersonType.Shaman when isWalking:
                return FirstShamanWalking + tribe;
            case PersonType.Shaman:
                return FirstShamanStanding + tribe;
            case not PersonType.Shaman when activity == PersonActivity.Praying:
                return FollowerPraying;
            case not PersonType.Shaman when activity == PersonActivity.Refusing:
                return FollowerRefusing;
            case PersonType.Preacher when !isWalking:
                return PreacherStanding;
            default:
                if (isWalking)
                {
                    return FollowerWalking;
                }

                return FollowerStanding;
        }
    }

    private static int GetWildmanAnimationIndex(PersonActivity activity)
    {
        switch (activity)
        {
            case PersonActivity.Walking:
                return WildmanWalking;
            case PersonActivity.Eating:
                return WildmanEating;
            case PersonActivity.ScoopingWater:
                return WildmanScoopingWater;
            case PersonActivity.Drinking:
                return WildmanDrinking;
            default:
                return WildmanStanding;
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
