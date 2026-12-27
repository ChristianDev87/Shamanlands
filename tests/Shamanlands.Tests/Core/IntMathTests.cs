using Shamanlands.Core.Common;

namespace Shamanlands.Tests.Core;

public sealed class IntMathTests
{
    [Fact]
    public void Sqrt_SquareNumber_ReturnsRoot()
    {
        for (long root = 0; root < 2000; root++)
        {
            Assert.Equal(root, IntMath.Sqrt(root * root));
        }
    }

    [Fact]
    public void Sqrt_NumberBelowNextSquare_RoundsDown()
    {
        for (long root = 0; root < 2000; root++)
        {
            Assert.Equal(root, IntMath.Sqrt(root * root + 2 * root));
        }
    }

    [Fact]
    public void Sqrt_MaxValue_DoesNotOverflow()
    {
        Assert.Equal(3037000499, IntMath.Sqrt(long.MaxValue));
    }
}
