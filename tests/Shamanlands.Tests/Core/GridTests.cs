using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class GridTests
{
    private readonly Grid _grid = new Grid(8);

    [Theory]
    [InlineData(3, 2, 19)]
    [InlineData(8, 0, 0)]
    [InlineData(-1, -1, 63)]
    [InlineData(-9, 17, 15)]
    public void GetIndex_AnyCell_WrapsAround(int x, int y, int expected)
    {
        Assert.Equal(expected, _grid.GetIndex(new Cell(x, y)));
    }

    [Theory]
    [InlineData(1, 1, 4, 2, 3)]
    [InlineData(0, 0, 7, 0, 1)]
    [InlineData(7, 7, 0, 5, 2)]
    [InlineData(0, 0, 4, 4, 4)]
    public void GetDistance_TwoCells_ReturnsShortestDistance(int fromX, int fromY, int toX, int toY, int expected)
    {
        Assert.Equal(expected, _grid.GetDistance(new Cell(fromX, fromY), new Cell(toX, toY)));
    }

    [Fact]
    public void Constructor_SizeIsNotPowerOfTwo_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Grid(100));
    }
}
