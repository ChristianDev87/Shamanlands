namespace Shamanlands.Core.People;

/// <summary>What a person is doing at the moment. Determines the animation.</summary>
public enum PersonActivity
{
    /// <summary>Stands around.</summary>
    Standing,

    /// <summary>Walks.</summary>
    Walking,

    /// <summary>Picks something from a tree.</summary>
    Eating,

    /// <summary>Squats down and scoops water.</summary>
    ScoopingWater,

    /// <summary>Drinks the scooped water.</summary>
    Drinking,

    /// <summary>Raises both arms because the destination cannot be reached.</summary>
    Refusing,

    /// <summary>Kneels and prays until the next command.</summary>
    Praying,

    /// <summary>Dances to let a stone circle rise. The shaman does not obey commands in the meantime.</summary>
    Summoning,
}
