using Shamanlands.Core.Buildings;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

public sealed class StoneCircleLevelerTests
{
    private const int CircleHeight = 512;

    private static readonly Cell Center = new Cell(8, 8);

    [Fact]
    public void Update_Slope_FlattensCellsOfAllStones()
    {
        Heightmap heightmap = Apply(CreateSlope(100), Array.Empty<Building>());

        foreach (Cell offset in StoneCircle.StoneOffsets)
        {
            Assert.Equal(0, heightmap.GetHeightRange(Center + offset));
            Assert.Equal(CircleHeight, heightmap.GetHeight(Center + offset));
        }
    }

    [Fact]
    public void Update_SteepSlope_LimitsStepAtTheBorder()
    {
        Heightmap heightmap = Apply(CreateSlope(1000), Array.Empty<Building>());

        Assert.Equal(CircleHeight + 1382, heightmap.GetHeight(Center + new Cell(5, 0)));
        Assert.Equal(14000, heightmap.GetHeight(Center + new Cell(6, 0)));
    }

    [Fact]
    public void Update_BuildingNextToCircle_KeepsItsTerrain()
    {
        Cell cell = Center + new Cell(3, 0);
        BuildingPlacement placement = new BuildingPlacement(0, 0, rotation: 0, new Cell[] { cell });
        Building building = new Building(BuildingType.GuardTower, tribe: 0, level: 0, style: 0, placement);

        Heightmap heightmap = Apply(CreateSlope(100), new Building[] { building });

        Assert.Equal(1200, heightmap.GetHeight(cell + new Cell(1, 0)));
    }

    [Fact]
    public void Update_Terrain_MovesFromInsideToOutside()
    {
        Heightmap heightmap = CreateSlope(100);
        StoneCircleLeveler leveler = new StoneCircleLeveler(heightmap, Array.Empty<Building>());

        leveler.Update(new StoneCircle(tribe: 0, Center, CircleHeight), tick: 18);

        Assert.Equal(CircleHeight, heightmap.GetHeight(Center));
        Assert.Equal(600, heightmap.GetHeight(Center + new Cell(-2, 0)));
    }

    private static Heightmap Apply(Heightmap heightmap, Building[] buildings)
    {
        StoneCircle circle = new StoneCircle(tribe: 0, Center, CircleHeight);
        StoneCircleLeveler leveler = new StoneCircleLeveler(heightmap, buildings);
        for (int tick = 1; tick <= StoneCircleLeveler.LastTick; tick++)
        {
            leveler.Update(circle, tick);
        }

        return heightmap;
    }

    private static Heightmap CreateSlope(int heightPerCell)
    {
        Grid grid = new Grid(16);
        int[] heights = new int[grid.CellCount];
        for (int i = 0; i < heights.Length; i++)
        {
            heights[i] = i % grid.Size * heightPerCell;
        }

        return new Heightmap(grid, heights);
    }
}
