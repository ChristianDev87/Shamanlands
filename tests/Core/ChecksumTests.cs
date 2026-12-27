using Shamanlands.Core;

namespace Shamanlands.Tests;

public sealed class ChecksumTests
{
    [Fact]
    public void The_checksum_depends_on_values_and_their_order()
    {
        Assert.Equal(SumOf(1, 2), SumOf(1, 2));
        Assert.NotEqual(SumOf(1, 2), SumOf(2, 1));
        Assert.NotEqual(SumOf(1, 2), SumOf());
    }

    private static ulong SumOf(params int[] numbers)
    {
        var sum = new Checksum();
        foreach (int number in numbers)
        {
            sum.Add(number);
        }

        return sum.Value;
    }
}
