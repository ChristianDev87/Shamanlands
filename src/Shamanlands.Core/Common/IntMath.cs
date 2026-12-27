namespace Shamanlands.Core.Common;

/// <summary>Integer math functions. The simulation avoids floating point to stay deterministic.</summary>
public static class IntMath
{
    /// <summary>Returns the square root of a non-negative number, rounded down.</summary>
    public static long Sqrt(long value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);

        // Digit-by-digit method, starting with the largest power of four
        long remainder = value;
        long root = 0;
        long bit = 1L << 62;
        while (bit > value)
        {
            bit >>= 2;
        }

        while (bit != 0)
        {
            if (remainder >= root + bit)
            {
                remainder -= root + bit;
                root = (root >> 1) + bit;
            }
            else
            {
                root >>= 1;
            }

            bit >>= 2;
        }

        return root;
    }
}
