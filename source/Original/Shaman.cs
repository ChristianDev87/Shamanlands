namespace Shamanlands.Original;

/// <summary>Where a shaman stands at the beginning of a mission.</summary>
/// <param name="Tribe">0 belongs to the player.</param>
/// <param name="X">From the left edge of the map, in steps.</param>
/// <param name="Y">From the upper edge of the map, in steps.</param>
public readonly record struct Shaman(int Tribe, int X, int Y)
{
    /// <summary>The original divides every cell into so many steps.</summary>
    public const int StepsPerCell = 512;
}
