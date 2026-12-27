using Shamanlands.Core;

namespace Shamanlands.Tests;

public sealed class WholeNumbersTests
{
    [Fact]
    public void The_square_root_is_rounded_down()
    {
        for (long root = 0; root < 2000; root++)
        {
            Assert.Equal(root, WholeNumbers.SquareRoot(root * root));
            Assert.Equal(root, WholeNumbers.SquareRoot(root * root + 2 * root));
        }

        Assert.Equal(3037000499, WholeNumbers.SquareRoot(long.MaxValue));
    }
}
