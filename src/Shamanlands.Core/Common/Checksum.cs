namespace Shamanlands.Core.Common;

/// <summary>
/// Computes an order-dependent 64-bit checksum (FNV-1a). Used to compare simulation states for determinism.
/// </summary>
public sealed class Checksum
{
    // FNV-1a parameters
    private const ulong OffsetBasis = 0xCBF29CE484222325;
    private const ulong Prime = 0x100000001B3;

    /// <summary>Gets the checksum of all values added so far.</summary>
    public ulong Value { get; private set; } = OffsetBasis;

    /// <summary>Adds a value.</summary>
    public void Add(ulong value)
    {
        Value = unchecked((Value ^ value) * Prime);
    }

    /// <summary>Adds a value, reinterpreted as an unsigned 32-bit integer.</summary>
    public void Add(int value)
    {
        Add((ulong)unchecked((uint)value));
    }
}
