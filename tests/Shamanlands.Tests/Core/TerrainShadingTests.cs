using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class TerrainShadingTests
{
    private readonly TerrainShading _shading = new TerrainShading(CreatePeak());

    [Theory]
    [InlineData(0, 0, 128)]
    [InlineData(3, 4, 170)]
    [InlineData(4, 5, 170)]
    [InlineData(4, 4, 43)]
    [InlineData(5, 4, 128)]
    public void GetShade_TerrainWithPeak_ReturnsExpected(int x, int y, int expected)
    {
        Assert.Equal(expected, _shading.GetShade(new Cell(x, y)));
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(4, 4, 22)]
    [InlineData(3, 3, 5)]
    [InlineData(3, 4, 11)]
    public void GetSlope_TerrainWithPeak_ReturnsExpected(int x, int y, int expected)
    {
        Assert.Equal(expected, _shading.GetSlope(new Cell(x, y)));
    }

    private static Heightmap CreatePeak()
    {
        Grid grid = new Grid(8);
        int[] heights = new int[grid.CellCount];
        heights[grid.GetIndex(new Cell(4, 4))] = 400;
        return new Heightmap(grid, heights);
    }
}
