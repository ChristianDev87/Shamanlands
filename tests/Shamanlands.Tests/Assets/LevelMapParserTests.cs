using Shamanlands.Assets;
using Shamanlands.Assets.Levels;

namespace Shamanlands.Tests.Assets;

public sealed class LevelMapParserTests
{
    private const int ObjectsOffset = 81987;
    private const int ObjectSize = 55;

    private readonly byte[] _data = new byte[ObjectsOffset + ObjectSize * 2000];

    [Fact]
    public void Parse_Heights_FlipsRows()
    {
        // Second row, third column
        _data[(LevelMap.Size + 2) * 2] = 0x02;
        _data[(LevelMap.Size + 2) * 2 + 1] = 0x01;

        LevelMap map = LevelMapParser.Parse(new AssetFile("test.dat", _data));

        Assert.Equal(0x0102, map.Heights[127 * LevelMap.Size + 2]);
        Assert.Equal(0, map.Heights[LevelMap.Size + 2]);
    }

    [Fact]
    public void Parse_People_SortsByTribe()
    {
        // Model, class, tribe, x, y
        byte[] secondTribe = { 7, 1, 1, 0x80, 0x0A, 0x80, 0x06 };
        byte[] firstTribe = { 7, 1, 0, 0x00, 0x02, 0x00, 0x00 };
        secondTribe.CopyTo(_data, ObjectsOffset);
        firstTribe.CopyTo(_data, ObjectsOffset + ObjectSize);

        LevelMap map = LevelMapParser.Parse(new AssetFile("test.dat", _data));

        Assert.Equal(2, map.People.Count);
        Assert.Equal(PersonSpawn.ShamanModel, map.People[0].Model);
        Assert.Equal(0, map.People[0].Tribe);
        Assert.Equal(512, map.People[0].X);
        Assert.Equal(0, map.People[0].Y);
        Assert.Equal(1, map.People[1].Tribe);
        Assert.Equal(0x0A80, map.People[1].X);
        Assert.Equal(65536 - 0x0680, map.People[1].Y);
    }

    [Fact]
    public void Parse_Building_ReturnsCellAndRotation()
    {
        // Model, class, tribe, x, y, angle
        byte[] temple = { 5, 2, 3, 0x00, 0x04, 0x00, 0x02, 0x00, 0x06 };
        temple.CopyTo(_data, ObjectsOffset);

        BuildingSpawn building = Assert.Single(LevelMapParser.Parse(new AssetFile("test.dat", _data)).Buildings);

        Assert.Equal(5, building.Model);
        Assert.Equal(3, building.Tribe);
        Assert.Equal(2, building.Column);
        Assert.Equal(126, building.Row);
        Assert.Equal(3, building.Rotation);
    }

    [Fact]
    public void Parse_Scenery_ReturnsOnlyTrees()
    {
        // Model, class, tribe, x, y, unused, angle. The second object is a stone head
        byte[] tree = { 6, 5, 255, 0x00, 0x05, 0x00, 0x03, 0, 0, 0, 0x00, 0x04 };
        byte[] head = { 9, 5, 255, 0x00, 0x05, 0x00, 0x03, 0, 0, 0, 0x00, 0x04 };
        tree.CopyTo(_data, ObjectsOffset);
        head.CopyTo(_data, ObjectsOffset + ObjectSize);

        TreeSpawn spawn = Assert.Single(LevelMapParser.Parse(new AssetFile("test.dat", _data)).Trees);

        Assert.Equal(6, spawn.Model);
        Assert.Equal(2, spawn.Column);
        Assert.Equal(126, spawn.Row);
        Assert.Equal(2, spawn.Rotation);
    }

    [Fact]
    public void Parse_Scenery_ReturnsPlants()
    {
        // Model, class, tribe, x, y
        byte[] cattail = { 8, 5, 255, 0x00, 0x05, 0x00, 0x03 };
        cattail.CopyTo(_data, ObjectsOffset);

        PlantSpawn plant = Assert.Single(LevelMapParser.Parse(new AssetFile("test.dat", _data)).Plants);

        Assert.Equal(8, plant.Model);
        Assert.Equal(2, plant.Column);
        Assert.Equal(126, plant.Row);
    }

    [Fact]
    public void Parse_FileTooShort_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => LevelMapParser.Parse(new AssetFile("test.dat", new byte[100])));
    }
}
