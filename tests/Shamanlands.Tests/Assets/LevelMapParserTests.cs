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
    public void Parse_Shamans_SortsByTribe()
    {
        // Model, class, tribe, x, y
        byte[] secondTribe = { 7, 1, 1, 0x80, 0x0A, 0x80, 0x06 };
        byte[] firstTribe = { 7, 1, 0, 0x00, 0x02, 0x00, 0x00 };
        secondTribe.CopyTo(_data, ObjectsOffset);
        firstTribe.CopyTo(_data, ObjectsOffset + ObjectSize);

        LevelMap map = LevelMapParser.Parse(new AssetFile("test.dat", _data));

        Assert.Equal(2, map.Shamans.Count);
        Assert.Equal(0, map.Shamans[0].Tribe);
        Assert.Equal(512, map.Shamans[0].X);
        Assert.Equal(0, map.Shamans[0].Y);
        Assert.Equal(1, map.Shamans[1].Tribe);
        Assert.Equal(0x0A80, map.Shamans[1].X);
        Assert.Equal(65536 - 0x0680, map.Shamans[1].Y);
    }

    [Fact]
    public void Parse_FileTooShort_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => LevelMapParser.Parse(new AssetFile("test.dat", new byte[100])));
    }
}
