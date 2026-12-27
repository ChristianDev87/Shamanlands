namespace Shamanlands.Core;

/// <summary>Calculations without floating point numbers, so they are the same on every computer.</summary>
public static class WholeNumbers
{
    // The largest power of four that fits
    private const long LargestDigit = 0x4000000000000000;

    /// <summary>Square root of a number that is not negative, rounded down.</summary>
    public static long SquareRoot(long number)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(number);
        // Decides one binary digit after the other, beginning with the largest
        long rest = number;
        long root = 0;
        long digit = LargestDigit;
        while (digit > number)
        {
            digit /= 4;
        }

        while (digit > 0)
        {
            if (rest >= root + digit)
            {
                rest -= root + digit;
                root = root / 2 + digit;
            }
            else
            {
                root /= 2;
            }

            digit /= 4;
        }

        return root;
    }
}
