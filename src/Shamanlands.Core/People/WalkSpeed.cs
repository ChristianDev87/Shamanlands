namespace Shamanlands.Core.People;

/// <summary>Walking speeds, measured in the original.</summary>
internal static class WalkSpeed
{
    // Everybody is between 1/16 and 5/16 faster than the base speed
    private const int MinFactor = 1088;
    private const int FactorRange = 257;
    private const int FactorUnit = 1024;

    // Any large odd number that distributes consecutive numbers evenly
    private const uint HashMultiplier = 2246822519;

    /// <summary>Returns the speed of a person on flat terrain in units per tick.</summary>
    public static int Get(Person person)
    {
        uint hash = unchecked((uint)(person.Id * 8 + (int)person.Type) * HashMultiplier) >> 16;
        return GetBaseSpeed(person.Type) * (MinFactor + (int)(hash % FactorRange)) / FactorUnit;
    }

    // Twice the values in levels/constant.dat (P3CONST_..._SPEED), because the original has 512 units per cell
    private static int GetBaseSpeed(PersonType type)
    {
        switch (type)
        {
            case PersonType.Wildman:
                // Not part of the file. Measured with 22 wildmen
                return 80;
            case PersonType.Brave:
                return 140;
            case PersonType.Warrior:
                return 118;
            case PersonType.Preacher:
                return 116;
            case PersonType.Spy:
                return 132;
            case PersonType.Firewarrior:
                return 110;
            case PersonType.Shaman:
                return 116;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown person type.");
        }
    }
}
