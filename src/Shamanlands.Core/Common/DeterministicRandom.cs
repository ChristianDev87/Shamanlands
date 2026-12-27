namespace Shamanlands.Core.Common;

/// <summary>
/// Pseudo-random number generator (SplitMix64) that produces the same sequence on every platform. The simulation must
/// not use any other source of randomness.
/// </summary>
public sealed class DeterministicRandom
{
    /// <summary>Initializes the generator with a seed.</summary>
    public DeterministicRandom(ulong seed)
    {
        State = seed;
    }

    /// <summary>Gets the internal state, for checksums and saved games.</summary>
    public ulong State { get; private set; }

    /// <summary>Returns a non-negative integer that is less than <paramref name="maxValue"/>.</summary>
    public int Next(int maxValue)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxValue);
        return (int)(NextUInt64() % (ulong)maxValue);
    }

    private ulong NextUInt64()
    {
        unchecked
        {
            State += 0x9E3779B97F4A7C15;
            ulong z = State;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EB;
            return z ^ (z >> 31);
        }
    }
}
