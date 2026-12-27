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
    private const int SceneryAngleOffset = 10;

    private const byte PersonClass = 1;
    private const byte BuildingClass = 2;
    private const byte SceneryClass = 5;
    private const byte LastTreeModel = 6;
    private const byte LastPlantModel = 8;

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

        return new LevelMap(
            ParseHeights(file.Data),
            ParsePeople(file.Data),
            ParseBuildings(file.Data),
            ParseTrees(file.Data),
            ParsePlants(file.Data));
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

    private static List<PersonSpawn> ParsePeople(ReadOnlySpan<byte> data)
    {
        List<PersonSpawn> people = new List<PersonSpawn>();
        for (int i = 0; i < ObjectCount; i++)
        {
            ReadOnlySpan<byte> levelObject = data.Slice(ObjectsOffset + i * ObjectSize, ObjectSize);
            if (levelObject[ClassOffset] == PersonClass)
            {
                int x = BinaryPrimitives.ReadUInt16LittleEndian(levelObject[XOffset..]);
                int y = BinaryPrimitives.ReadUInt16LittleEndian(levelObject[YOffset..]);
                people.Add(new PersonSpawn(
                    levelObject[ModelOffset], levelObject[TribeOffset], x, (MapWidth - y) % MapWidth));
            }
        }

        // A stable sort, so that people of the same tribe stay in the order of the file
        return people.OrderBy(GetTribe).ToList();
    }

    private static int GetTribe(PersonSpawn person)
    {
        return person.Tribe;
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

            buildings.Add(new BuildingSpawn(
                levelObject[ModelOffset],
                levelObject[TribeOffset],
                ParseColumn(levelObject),
                ParseRow(levelObject),
                ParseRotation(levelObject[BuildingAngleOffset..])));
        }

        return buildings;
    }

    private static List<TreeSpawn> ParseTrees(ReadOnlySpan<byte> data)
    {
        List<TreeSpawn> trees = new List<TreeSpawn>();
        for (int i = 0; i < ObjectCount; i++)
        {
            ReadOnlySpan<byte> levelObject = data.Slice(ObjectsOffset + i * ObjectSize, ObjectSize);
            if (levelObject[ClassOffset] == SceneryClass && levelObject[ModelOffset] is > 0 and <= LastTreeModel)
            {
                trees.Add(new TreeSpawn(
                    levelObject[ModelOffset],
                    ParseColumn(levelObject),
                    ParseRow(levelObject),
                    ParseRotation(levelObject[SceneryAngleOffset..])));
            }
        }

        return trees;
    }

    private static List<PlantSpawn> ParsePlants(ReadOnlySpan<byte> data)
    {
        List<PlantSpawn> plants = new List<PlantSpawn>();
        for (int i = 0; i < ObjectCount; i++)
        {
            ReadOnlySpan<byte> levelObject = data.Slice(ObjectsOffset + i * ObjectSize, ObjectSize);
            if (levelObject[ClassOffset] == SceneryClass &&
                levelObject[ModelOffset] is > LastTreeModel and <= LastPlantModel)
            {
                plants.Add(new PlantSpawn(levelObject[ModelOffset], ParseColumn(levelObject), ParseRow(levelObject)));
            }
        }

        return plants;
    }

    private static int ParseColumn(ReadOnlySpan<byte> levelObject)
    {
        return BinaryPrimitives.ReadUInt16LittleEndian(levelObject[XOffset..]) / LevelMap.PositionUnitsPerCell;
    }

    private static int ParseRow(ReadOnlySpan<byte> levelObject)
    {
        int y = BinaryPrimitives.ReadUInt16LittleEndian(levelObject[YOffset..]);
        return LevelMap.Size - 1 - y / LevelMap.PositionUnitsPerCell;
    }

    private static int ParseRotation(ReadOnlySpan<byte> data)
    {
        return BinaryPrimitives.ReadUInt16LittleEndian(data) / AngleUnitsPerQuarterTurn % 4;
    }
}
