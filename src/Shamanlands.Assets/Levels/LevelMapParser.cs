using System.Buffers.Binary;

namespace Shamanlands.Assets.Levels;

/// <summary>Parses level files (levels/levl2NNN.dat).</summary>
public static class LevelMapParser
{
    private const int ObjectsOffset = 81987;
    private const int ObjectSize = 55;
    private const int ObjectCount = 2000;

    // Offsets within an object
    private const int ModelOffset = 0;
    private const int ClassOffset = 1;
    private const int TribeOffset = 2;
    private const int XOffset = 3;
    private const int YOffset = 5;
    private const int BuildingAngleOffset = 7;

    private const byte PersonClass = 1;
    private const byte ShamanModel = 7;
    private const byte BuildingClass = 2;

    // 2048 units per turn
    private const int AngleUnitsPerQuarterTurn = 512;

    private const int MapWidth = LevelMap.Size * LevelMap.PositionUnitsPerCell;

    /// <summary>Parses a level file.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public static LevelMap Parse(AssetFile file)
    {
        if (file.Data.Length < ObjectsOffset + ObjectCount * ObjectSize)
        {
            throw new AssetException(file.Name, "The file is too short.");
        }

        return new LevelMap(ParseHeights(file.Data), ParseShamans(file.Data), ParseBuildings(file.Data));
    }

    private static int[] ParseHeights(ReadOnlySpan<byte> data)
    {
        int[] heights = new int[LevelMap.Size * LevelMap.Size];
        for (int y = 0; y < LevelMap.Size; y++)
        {
            // The file stores the rows from south to north
            int row = (LevelMap.Size - y) % LevelMap.Size;
            for (int x = 0; x < LevelMap.Size; x++)
            {
                int offset = (row * LevelMap.Size + x) * sizeof(ushort);
                heights[y * LevelMap.Size + x] = BinaryPrimitives.ReadUInt16LittleEndian(data[offset..]);
            }
        }

        return heights;
    }

    private static List<ShamanSpawn> ParseShamans(ReadOnlySpan<byte> data)
    {
        List<ShamanSpawn> shamans = new List<ShamanSpawn>();
        for (int i = 0; i < ObjectCount; i++)
        {
            ReadOnlySpan<byte> levelObject = data.Slice(ObjectsOffset + i * ObjectSize, ObjectSize);
            if (levelObject[ClassOffset] == PersonClass && levelObject[ModelOffset] == ShamanModel)
            {
                int x = BinaryPrimitives.ReadUInt16LittleEndian(levelObject[XOffset..]);
                int y = BinaryPrimitives.ReadUInt16LittleEndian(levelObject[YOffset..]);
                shamans.Add(new ShamanSpawn(levelObject[TribeOffset], x, (MapWidth - y) % MapWidth));
            }
        }

        shamans.Sort(CompareByTribe);
        return shamans;
    }

    private static List<BuildingSpawn> ParseBuildings(ReadOnlySpan<byte> data)
    {
        List<BuildingSpawn> buildings = new List<BuildingSpawn>();
        for (int i = 0; i < ObjectCount; i++)
        {
            ReadOnlySpan<byte> levelObject = data.Slice(ObjectsOffset + i * ObjectSize, ObjectSize);
            if (levelObject[ClassOffset] != BuildingClass)
            {
                continue;
            }

            int x = BinaryPrimitives.ReadUInt16LittleEndian(levelObject[XOffset..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(levelObject[YOffset..]);
            int angle = BinaryPrimitives.ReadUInt16LittleEndian(levelObject[BuildingAngleOffset..]);
            buildings.Add(new BuildingSpawn(
                levelObject[ModelOffset],
                levelObject[TribeOffset],
                column: x / LevelMap.PositionUnitsPerCell,
                row: LevelMap.Size - 1 - y / LevelMap.PositionUnitsPerCell,
                rotation: angle / AngleUnitsPerQuarterTurn % 4));
        }

        return buildings;
    }

    private static int CompareByTribe(ShamanSpawn left, ShamanSpawn right)
    {
        return left.Tribe.CompareTo(right.Tribe);
    }
}
