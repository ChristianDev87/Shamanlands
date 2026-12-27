using Shamanlands.Core.Common;

namespace Shamanlands.Tests.Core;

public sealed class ChecksumTests
{
    [Fact]
    public void Value_SameValues_IsEqual()
    {
        Assert.Equal(ComputeChecksum(1, 2), ComputeChecksum(1, 2));
    }

    [Fact]
    public void Value_DifferentOrder_IsDifferent()
    {
        Assert.NotEqual(ComputeChecksum(1, 2), ComputeChecksum(2, 1));
    }

    private static ulong ComputeChecksum(params int[] values)
    {
        Checksum checksum = new Checksum();
        foreach (int value in values)
        {
            checksum.Add(value);
        }

        return checksum.Value;
    }
}
