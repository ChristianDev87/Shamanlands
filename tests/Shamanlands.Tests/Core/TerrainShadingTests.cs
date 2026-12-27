using Shamanlands.Core.Buildings;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class TerrainShadingTests
{
    private readonly TerrainShading _shading = new TerrainShading(CreatePeak(), MapObjects.Empty);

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

    [Fact]
    public void GetShade_Building_DarkensLowerLeftCorner()
    {
        BuildingPlacement placement = new BuildingPlacement(0, 0, rotation: 0, new Cell[] { new Cell(1, 7) });
        Building building = new Building(BuildingType.GuardTower, tribe: 0, level: 0, style: 0, placement);

        TerrainShading shading = new TerrainShading(
            CreatePeak(),
            CreateObjects(new Building[] { building }, Array.Empty<StoneCircle>(), Array.Empty<Tree>()));

        Assert.Equal(128 + 96, shading.GetShade(new Cell(1, 0)));
        Assert.Equal(128, shading.GetShade(new Cell(1, 7)));
    }

    [Fact]
    public void GetShade_TreeAndStone_DarkenTheirCells()
    {
        Tree[] trees = { new Tree(species: 0, new Cell(6, 0), rotation: 0) };
        StoneCircle[] circles = { new StoneCircle(tribe: 0, new Cell(4, 4), height: 0) };

        TerrainShading shading = new TerrainShading(
            CreateFlat(), CreateObjects(Array.Empty<Building>(), circles, trees));

        Assert.Equal(128 + 96, shading.GetShade(new Cell(6, 1)));
        Assert.Equal(128 + 64, shading.GetShade(new Cell(1, 5)));
    }

    private static MapObjects CreateObjects(Building[] buildings, StoneCircle[] circles, Tree[] trees)
    {
        return new MapObjects(Array.Empty<PersonPlacement>(), buildings, circles, trees, Array.Empty<Plant>());
    }

    private static Heightmap CreateFlat()
    {
        Grid grid = new Grid(8);
        return new Heightmap(grid, new int[grid.CellCount]);
    }

    private static Heightmap CreatePeak()
    {
        Grid grid = new Grid(8);
        int[] heights = new int[grid.CellCount];
        heights[grid.GetIndex(new Cell(4, 4))] = 400;
        return new Heightmap(grid, heights);
    }
}
