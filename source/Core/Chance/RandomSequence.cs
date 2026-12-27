namespace Shamanlands.Core;

/// <summary>
/// The only source of chance. The same seed gives the same sequence on every computer, and the same one as in the
/// old project, so that both can be compared tick by tick.
/// </summary>
public sealed class RandomSequence(ulong seed)
{
    // SplitMix64, the numbers belong to the method
    private const ulong Step = 0x9E3779B97F4A7C15;
    private const ulong FirstFactor = 0xBF58476D1CE4E5B9;
    private const ulong SecondFactor = 0x94D049BB133111EB;

    /// <summary>The place in the sequence, for checksums and saved games.</summary>
    public ulong State { get; private set; } = seed;

    /// <summary>A number from 0 up to, but not including, <paramref name="limit"/>.</summary>
    public int Below(int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        return (int)(Next() % (ulong)limit);
    }

    private ulong Next()
    {
        unchecked
        {
            State += Step;
            ulong mixed = State;
            mixed = (mixed ^ (mixed >> 30)) * FirstFactor;
            mixed = (mixed ^ (mixed >> 27)) * SecondFactor;
            return mixed ^ (mixed >> 31);
        }
    }
}
