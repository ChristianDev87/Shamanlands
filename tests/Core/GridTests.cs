using Shamanlands.Core;

namespace Shamanlands.Tests;

public sealed class GridTests
{
    private readonly Grid _grid = new(8);

    [Fact]
    public void The_map_wraps_around_at_its_edges()
    {
        Assert.Equal(19, _grid.Index(new Cell(3, 2)));
        Assert.Equal(_grid.Index(new Cell(0, 0)), _grid.Index(new Cell(8, 0)));
        Assert.Equal(_grid.Index(new Cell(7, 7)), _grid.Index(new Cell(-1, -1)));
        Assert.Equal(_grid.Index(new Cell(7, 1)), _grid.Index(new Cell(-9, 17)));
    }

    [Fact]
    public void Distances_take_the_shorter_way_across_the_edge()
    {
        Assert.Equal(3, _grid.CellsBetween(new Cell(1, 1), new Cell(4, 2)));
        Assert.Equal(1, _grid.CellsBetween(new Cell(0, 0), new Cell(7, 0)));
        Assert.Equal(2, _grid.CellsBetween(new Cell(7, 7), new Cell(0, 5)));
        Assert.Equal(4, _grid.CellsBetween(new Cell(0, 0), new Cell(4, 4)));
    }
}
