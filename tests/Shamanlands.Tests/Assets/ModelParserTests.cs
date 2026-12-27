using System.Buffers.Binary;
using System.Numerics;
using Shamanlands.Assets;
using Shamanlands.Assets.Models;

namespace Shamanlands.Tests.Assets;

public sealed class ModelParserTests
{
    private readonly byte[] _objects = new byte[54];
    private readonly byte[] _faces = new byte[60];
    private readonly byte[] _points = new byte[4 * 6];

    public ModelParserTests()
    {
        // One square face with four points, scaled by one half
        BinaryPrimitives.WriteUInt16LittleEndian(_objects.AsSpan(4), 4);
        BinaryPrimitives.WriteInt32LittleEndian(_objects.AsSpan(12), 32768);
        BinaryPrimitives.WriteInt32LittleEndian(_objects.AsSpan(16), 1);
        BinaryPrimitives.WriteInt32LittleEndian(_objects.AsSpan(20), 2);
        BinaryPrimitives.WriteInt32LittleEndian(_objects.AsSpan(24), 1);

        // Seen from the south, clockwise from the lower left corner
        short[] coordinates = { 0, 0, 0, 0, 2, 0, 2, 2, 0, 2, 0, 0 };
        for (int i = 0; i < coordinates.Length; i++)
        {
            BinaryPrimitives.WriteInt16LittleEndian(_points.AsSpan(i * 2), coordinates[i]);
        }

        SetTile(9);
        _faces[6] = 4;
        for (int i = 0; i < 4; i++)
        {
            _faces[40 + i * 2] = (byte)i;
        }
    }

    [Fact]
    public void Parse_SquareFace_CreatesTwoTriangles()
    {
        Model model = ParseModel();

        Assert.Equal(6, model.Opaque.Positions.Count);
        Assert.Equal(new Vector3(0, 1, 0), model.Opaque.Positions[1]);
        Assert.Equal(new Vector3(0, 0, 1), model.Opaque.Normals[0]);
        Assert.Empty(model.Flames.Positions);
    }

    [Fact]
    public void Parse_Tile_ReturnsAtlasCoordinates()
    {
        // Second column and second row of the atlas, half a pixel inside
        Vector2 expected = new Vector2(32.5f / 256, 32.5f / 1024);

        Assert.Equal(expected, ParseModel().Opaque.TextureCoordinates[0]);
    }

    [Fact]
    public void Parse_CutoutFlag_CreatesCutoutFace()
    {
        _faces[7] = 7;

        Model model = ParseModel();

        Assert.Empty(model.Opaque.Positions);
        Assert.Equal(6, model.Cutout.Positions.Count);
    }

    [Fact]
    public void Parse_StoneSign_UsesTribeColor()
    {
        SetTile(194);

        Model model = ModelParser.Parse(CreateBank(), index: 0, poseIndex: 0, tribe: 3);

        // Tile 197 is in column 5 and row 24
        Assert.Equal(new Vector2(160.5f / 256, 768.5f / 1024), model.Opaque.TextureCoordinates[0]);
    }

    [Fact]
    public void Parse_FlameTile_CreatesFlame()
    {
        SetTile(92);

        Model model = ParseModel();

        Assert.Empty(model.Opaque.Positions);
        Assert.Equal(6, model.Flames.Positions.Count);
    }

    [Fact]
    public void Parse_InvalidPointIndex_ThrowsAssetException()
    {
        _faces[40] = 4;

        Assert.Throws<AssetException>(ParseModel);
    }

    [Fact]
    public void Parse_UnknownModel_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => ModelParser.Parse(CreateBank(), index: 1, poseIndex: 1));
    }

    private void SetTile(byte tile)
    {
        _faces[2] = tile;
    }

    private Model ParseModel()
    {
        return ModelParser.Parse(CreateBank(), index: 0, poseIndex: 0);
    }

    private ModelBank CreateBank()
    {
        return new ModelBank(
            new AssetFile("objects", _objects), new AssetFile("faces", _faces), new AssetFile("points", _points));
    }
}
