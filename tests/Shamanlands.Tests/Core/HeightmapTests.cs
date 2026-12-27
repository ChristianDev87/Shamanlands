using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class HeightmapTests
{
    private static readonly Cell Peak = new Cell(4, 4);

    [Fact]
    public void IsLand_OneCornerAboveSeaLevel_ReturnsTrue()
    {
        Heightmap heightmap = CreateHeightmap(baseHeight: -300, peakHeight: 1);

        Assert.True(heightmap.IsLand(Peak));
        Assert.True(heightmap.IsLand(new Cell(3, 3)));
        Assert.False(heightmap.IsLand(new Cell(5, 4)));
    }

    [Fact]
    public void IsWalkable_CellBelowSeaLevel_ReturnsFalse()
    {
        Heightmap heightmap = CreateHeightmap(baseHeight: -300, peakHeight: 1);

        Assert.True(heightmap.IsWalkable(new Cell(3, 4)));
        Assert.False(heightmap.IsWalkable(new Cell(0, 0)));
    }

    [Fact]
    public void GetHeightRange_CornersBelowSeaLevel_CountAsZero()
    {
        Heightmap heightmap = CreateHeightmap(baseHeight: -5000, peakHeight: 100);

        Assert.Equal(100, heightmap.GetHeightRange(Peak));
        Assert.Equal(0, heightmap.GetHeightRange(new Cell(0, 0)));
    }

    [Theory]
    [InlineData(1536, false)]
    [InlineData(1537, true)]
    public void IsSteep_HeightRangeAtLimit_ReturnsExpected(int heightRange, bool expected)
    {
        Heightmap heightmap = CreateHeightmap(baseHeight: 100, peakHeight: 100 + heightRange);

        Assert.Equal(expected, heightmap.IsSteep(Peak));
    }

    [Fact]
    public void CanWalk_SteepCell_OnlyAllowsDownhill()
    {
        Heightmap heightmap = CreateHeightmap(baseHeight: 100, peakHeight: 3000);

        Assert.True(heightmap.CanWalk(Peak, new Cell(5, 4)));
        Assert.False(heightmap.CanWalk(new Cell(5, 4), Peak));
    }

    private static Heightmap CreateHeightmap(int baseHeight, int peakHeight)
    {
        Grid grid = new Grid(8);
        int[] heights = new int[grid.CellCount];
        Array.Fill(heights, baseHeight);
        heights[grid.GetIndex(Peak)] = peakHeight;
        return new Heightmap(grid, heights);
    }
}
