using Shamanlands.Assets;
using Shamanlands.Assets.Buildings;

namespace Shamanlands.Tests.Assets;

public sealed class BuildingShapeParserTests
{
    private const int TableSize = 64 * 48;

    [Fact]
    public void Parse_Shape_FlipsRows()
    {
        // Two columns and three rows, stored from south to north. Only the lowest bit marks occupied cells
        byte[] cells = { 4, 3, 4, 6, 4, 4 };
        byte[] data = new byte[TableSize + cells.Length];
        data[0] = 2;
        data[1] = 3;
        data[2] = 2;
        data[3] = 0;
        cells.CopyTo(data, TableSize);

        BuildingShape shape = BuildingShapeParser.Parse(new AssetFile("test.dat", data))[0];

        Assert.Equal(2, shape.Width);
        Assert.Equal(3, shape.Depth);
        Assert.Equal(1, shape.AnchorColumn);
        Assert.Equal(2, shape.AnchorRow);
        Assert.Equal(new bool[] { false, false, false, false, false, true }, shape.OccupiedCells);
    }

    [Fact]
    public void Parse_CellsMissing_ThrowsAssetException()
    {
        byte[] data = new byte[TableSize];
        data[0] = 1;
        data[1] = 1;

        Assert.Throws<AssetException>(() => BuildingShapeParser.Parse(new AssetFile("test.dat", data)));
    }
}
