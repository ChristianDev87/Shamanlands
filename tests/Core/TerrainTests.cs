using Shamanlands.Core;

namespace Shamanlands.Tests;

public sealed class TerrainTests
{
    private static readonly Cell Corner = new(4, 4);

    [Fact]
    public void One_corner_above_water_is_enough_to_walk()
    {
        Terrain terrain = GroundWithCorner(ground: -300, height: 1);
        Assert.True(terrain.IsDry(new Cell(4, 4)));
        Assert.True(terrain.IsDry(new Cell(3, 3)));
        Assert.False(terrain.IsDry(new Cell(5, 4)));
        Assert.True(terrain.HasFooting(new Cell(3, 4)));
        Assert.False(terrain.HasFooting(new Cell(0, 0)));
    }

    [Fact]
    public void Under_water_the_depth_does_not_count_as_a_slope()
    {
        Terrain terrain = GroundWithCorner(ground: -5000, height: 100);
        Assert.Equal(100, terrain.HeightSpan(Corner));
        Assert.Equal(0, terrain.HeightSpan(new Cell(0, 0)));
    }

    [Fact]
    public void Ground_is_too_steep_from_more_than_1536_within_a_cell()
    {
        Assert.False(GroundWithCorner(ground: 100, height: 1636).IsTooSteep(Corner));
        Assert.True(GroundWithCorner(ground: 100, height: 1637).IsTooSteep(Corner));
    }

    [Fact]
    public void A_cell_that_is_too_steep_can_only_be_left_downwards()
    {
        // The peak makes four cells too steep
        Terrain terrain = GroundWithCorner(ground: 100, height: 3000);
        Assert.True(terrain.CanStep(Corner, new Cell(5, 4)));
        Assert.False(terrain.CanStep(new Cell(5, 4), Corner));
        Assert.True(terrain.CanStep(Corner, new Cell(3, 4)));
        Assert.False(terrain.CanStep(new Cell(3, 4), Corner));
    }

    // Flat ground of eight by eight cells with a single corner of another height
    private static Terrain GroundWithCorner(int ground, int height)
    {
        var grid = new Grid(8);
        int[] heights = new int[grid.CellCount];
        Array.Fill(heights, ground);
        heights[grid.Index(Corner)] = height;
        return new Terrain(grid, heights);
    }
}
