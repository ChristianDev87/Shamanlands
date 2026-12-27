namespace Shamanlands.Core;

/// <summary>
/// Adds up numbers in order (FNV-1a). Two equal checksums mean that two states are equal. The recorder of the old
/// project works it out in the same way.
/// </summary>
public sealed class Checksum
{
    // Both numbers belong to the method
    private const ulong Beginning = 0xCBF29CE484222325;
    private const ulong Factor = 0x100000001B3;

    /// <summary>Everything added so far.</summary>
    public ulong Value { get; private set; } = Beginning;

    /// <summary>The next number.</summary>
    public void Add(ulong number)
    {
        Value = unchecked((Value ^ number) * Factor);
    }

    /// <summary>The next number, taken as 32 bits without a sign.</summary>
    public void Add(int number)
    {
        Add((ulong)unchecked((uint)number));
    }
}
