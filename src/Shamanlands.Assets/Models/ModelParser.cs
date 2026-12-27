using System.Buffers.Binary;
using System.Numerics;

namespace Shamanlands.Assets.Models;

/// <summary>Parses the models of a model bank.</summary>
public static class ModelParser
{
    private const int ObjectSize = 54;
    private const int FaceSize = 60;
    private const int PointSize = 6;

    // Offsets within an object. The indices start with 1
    private const int PointCountOffset = 4;
    private const int ScaleOffset = 12;
    private const int FirstFaceOffset = 16;
    private const int EndFaceOffset = 20;
    private const int FirstPointOffset = 24;

    // Offsets within a face
    private const int TileOffset = 2;
    private const int CornerCountOffset = 6;
    private const int FlagsOffset = 7;
    private const int TextureCoordinatesOffset = 8;
    private const int PointIndicesOffset = 40;

    private const byte CutoutFlag = 1;

    private const float FixedPointOne = 65536;

    // Faces with this tile are placeholders for animated flames
    private const int FlameTile = 92;

    // Larger numbers mark faces with a single color. The original draws them as shadow, which is this tile
    private const int MaxTile = 255;
    private const int ShadowTile = 22;

    // The sign on the stones of a stone circle, followed by the same sign in the colors of the other tribes
    private const int StoneSignTile = 194;

    /// <summary>Returns the number of models in a bank.</summary>
    public static int GetModelCount(ModelBank bank)
    {
        return bank.Objects.Data.Length / ObjectSize;
    }

    /// <summary>Parses a model.</summary>
    /// <param name="bank">The model bank.</param>
    /// <param name="index">Index of the model that defines the faces.</param>
    /// <param name="poseIndex">Index of the model that defines the positions of the points.</param>
    /// <param name="tribe">Index of the tribe whose color is used for the stones of a stone circle.</param>
    /// <exception cref="AssetException">A file is invalid.</exception>
    public static Model Parse(ModelBank bank, int index, int poseIndex, int tribe = 0)
    {
        ReadOnlySpan<byte> modelObject = GetRecord(bank.Objects, index, ObjectSize);
        ReadOnlySpan<byte> poseObject = GetRecord(bank.Objects, poseIndex, ObjectSize);
        Vector3[] points = ParsePoints(
            bank.Points,
            firstPoint: ReadIndex(poseObject[FirstPointOffset..]),
            count: BinaryPrimitives.ReadUInt16LittleEndian(modelObject[PointCountOffset..]),
            scale: BinaryPrimitives.ReadUInt32LittleEndian(modelObject[ScaleOffset..]) / FixedPointOne);

        ModelSurfaceBuilder opaque = new ModelSurfaceBuilder();
        ModelSurfaceBuilder cutout = new ModelSurfaceBuilder();
        ModelSurfaceBuilder flames = new ModelSurfaceBuilder();
        int endFace = ReadIndex(modelObject[EndFaceOffset..]);
        for (int i = ReadIndex(modelObject[FirstFaceOffset..]); i < endFace; i++)
        {
            ReadOnlySpan<byte> face = GetRecord(bank.Faces, i, FaceSize);
            int tile = BinaryPrimitives.ReadUInt16LittleEndian(face[TileOffset..]);
            if (tile == StoneSignTile)
            {
                tile += tribe;
            }

            Vector3[] corners = ParseCorners(bank.Faces, face, points);
            if (tile == FlameTile)
            {
                flames.AddFace(corners, ParseTextureCoordinates(face, corners.Length));
            }
            else if ((face[FlagsOffset] & CutoutFlag) != 0)
            {
                cutout.AddFace(corners, ConvertToTexture(ParseTextureCoordinates(face, corners.Length), tile));
            }
            else
            {
                opaque.AddFace(corners, ConvertToTexture(ParseTextureCoordinates(face, corners.Length), tile));
            }
        }

        return new Model(opaque.Build(), cutout.Build(), flames.Build());
    }

    private static Vector3[] ParsePoints(AssetFile file, int firstPoint, int count, float scale)
    {
        Vector3[] points = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            ReadOnlySpan<byte> point = GetRecord(file, firstPoint + i, PointSize);
            int x = BinaryPrimitives.ReadInt16LittleEndian(point);
            int y = BinaryPrimitives.ReadInt16LittleEndian(point[2..]);
            int z = BinaryPrimitives.ReadInt16LittleEndian(point[4..]);

            // Z points north in the file
            points[i] = new Vector3(x, y, -z) * scale;
        }

        return points;
    }

    private static Vector3[] ParseCorners(AssetFile file, ReadOnlySpan<byte> face, Vector3[] points)
    {
        int count = face[CornerCountOffset];
        if (count != 3 && count != 4)
        {
            throw new AssetException(file.Name, $"A face has {count} corners.");
        }

        Vector3[] corners = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            int index = BinaryPrimitives.ReadUInt16LittleEndian(face[(PointIndicesOffset + i * sizeof(ushort))..]);
            if (index >= points.Length)
            {
                throw new AssetException(file.Name, $"Point {index} does not exist.");
            }

            corners[i] = points[index];
        }

        return corners;
    }

    /// <summary>Returns the coordinates within the tile from 0 to 1.</summary>
    private static Vector2[] ParseTextureCoordinates(ReadOnlySpan<byte> face, int count)
    {
        Vector2[] coordinates = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            ReadOnlySpan<byte> pair = face.Slice(TextureCoordinatesOffset + i * 2 * sizeof(uint), 2 * sizeof(uint));
            float u = BinaryPrimitives.ReadUInt32LittleEndian(pair) / FixedPointOne;
            float v = BinaryPrimitives.ReadUInt32LittleEndian(pair[sizeof(uint)..]) / FixedPointOne;
            coordinates[i] = new Vector2(ClampToTile(u), ClampToTile(v));
        }

        return coordinates;
    }

    private static float ClampToTile(float pixel)
    {
        // Half a pixel inside, so that the neighboring tile is not visible
        return Math.Clamp(pixel, 0.5f, ModelTexture.TileSize - 0.5f) / ModelTexture.TileSize;
    }

    private static Vector2[] ConvertToTexture(Vector2[] tileCoordinates, int tile)
    {
        if (tile > MaxTile)
        {
            tile = ShadowTile;
        }

        Vector2 tileOrigin = new Vector2(tile % ModelTexture.TilesPerRow, tile / ModelTexture.TilesPerRow);
        Vector2 tileCount = new Vector2(ModelTexture.TilesPerRow, ModelTexture.RowCount);
        Vector2[] coordinates = new Vector2[tileCoordinates.Length];
        for (int i = 0; i < coordinates.Length; i++)
        {
            coordinates[i] = (tileOrigin + tileCoordinates[i]) / tileCount;
        }

        return coordinates;
    }

    private static int ReadIndex(ReadOnlySpan<byte> data)
    {
        return BinaryPrimitives.ReadInt32LittleEndian(data) - 1;
    }

    private static ReadOnlySpan<byte> GetRecord(AssetFile file, int index, int size)
    {
        if (index < 0 || (index + 1L) * size > file.Data.Length)
        {
            throw new AssetException(file.Name, $"Entry {index} does not exist.");
        }

        return file.Data.AsSpan(index * size, size);
    }
}
