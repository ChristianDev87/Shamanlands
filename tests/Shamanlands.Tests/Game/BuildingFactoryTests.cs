using Shamanlands.Assets;
using Shamanlands.Assets.Buildings;
using Shamanlands.Assets.Levels;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;

namespace Shamanlands.Tests.Game;

public sealed class BuildingFactoryTests
{
    private const int TempleModel = 5;
    private const int FirstTempleShape = 55;

    private readonly BuildingShape[] _shapes = new BuildingShape[64];
    private readonly BuildingFactory _factory;

    public BuildingFactoryTests()
    {
        // 3 x 4 cells with a border of one cell, the anchor is in the second occupied row
        bool[] cells = new bool[5 * 6];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = i % 5 is >= 1 and <= 3 && i / 5 is >= 1 and <= 4;
        }

        Array.Fill(_shapes, new BuildingShape(5, 6, anchorColumn: 2, anchorRow: 2, cells));
        _factory = new BuildingFactory(_shapes, new DeterministicRandom(1));
    }

    [Fact]
    public void Create_Temple_PlacesModelOnAnchorCell()
    {
        Building temple = _factory.Create(new BuildingSpawn(TempleModel, tribe: 1, column: 10, row: 20, rotation: 0));

        Assert.Equal(BuildingType.Temple, temple.Type);
        Assert.Equal(1, temple.Tribe);
        Assert.Equal(10 * Heightmap.UnitsPerCell + 512, temple.Placement.X);
        Assert.Equal(20 * Heightmap.UnitsPerCell + 512, temple.Placement.Y);
        Assert.Equal(12, temple.Placement.Cells.Count);
        Assert.Equal(new Cell(9, 19), temple.Placement.Cells[0]);
    }

    [Fact]
    public void Create_RotatedBuilding_UsesShapeOfRotation()
    {
        _shapes[FirstTempleShape + 1] = new BuildingShape(1, 1, 0, 0, new bool[] { true });

        Building temple = _factory.Create(new BuildingSpawn(TempleModel, tribe: 1, column: 10, row: 20, rotation: 1));

        Assert.Equal(3, temple.Placement.Rotation);
        Assert.Equal(new Cell[] { new Cell(10, 20) }, temple.Placement.Cells);
    }

    [Fact]
    public void Create_Hut_ReturnsLevelAndStyle()
    {
        Building hut = _factory.Create(new BuildingSpawn(model: 3, tribe: 0, column: 0, row: 0, rotation: 0));

        Assert.Equal(BuildingType.Hut, hut.Type);
        Assert.Equal(2, hut.Level);
        Assert.InRange(hut.Style, 0, Building.HutStyleCount - 1);
    }

    [Fact]
    public void Create_NeutralBuilding_HasNoTribe()
    {
        Building vault = _factory.Create(new BuildingSpawn(model: 18, tribe: 255, column: 0, row: 0, rotation: 0));

        Assert.Equal(Building.NoTribe, vault.Tribe);
    }

    [Fact]
    public void Create_UnknownModel_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => _factory.Create(new BuildingSpawn(99, 0, 0, 0, 0)));
    }
}
