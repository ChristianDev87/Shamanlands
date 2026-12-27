using System.Buffers.Binary;

namespace Shamanlands.Assets.Buildings;

/// <summary>Parses the floor plans of the buildings (objects/SHAPES.DAT).</summary>
public static class BuildingShapeParser
{
    private const int ShapeCount = 64;
    private const int ShapeSize = 48;

    // Offsets within a shape
    private const int WidthOffset = 0;
    private const int DepthOffset = 1;
    private const int AnchorXOffset = 2;
    private const int AnchorZOffset = 3;
    private const int CellsOffset = 44;

    // The anchor is stored in half cells
    private const int AnchorUnitsPerCell = 2;

    private const byte OccupiedFlag = 1;

    /// <summary>Parses all shapes. Unused shapes are empty.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public static IReadOnlyList<BuildingShape> Parse(AssetFile file)
    {
        if (file.Data.Length < ShapeCount * ShapeSize)
        {
            throw new AssetException(file.Name, "The file is too short.");
        }

        List<BuildingShape> shapes = new List<BuildingShape>();
        for (int i = 0; i < ShapeCount; i++)
        {
            shapes.Add(ParseShape(file, i));
        }

        return shapes;
    }

    private static BuildingShape ParseShape(AssetFile file, int index)
    {
        ReadOnlySpan<byte> shape = file.Data.AsSpan(index * ShapeSize, ShapeSize);
        int width = shape[WidthOffset];
        int depth = shape[DepthOffset];
        long cellsStart = ShapeCount * ShapeSize + (long)BinaryPrimitives.ReadUInt32LittleEndian(shape[CellsOffset..]);
        if (cellsStart + width * depth > file.Data.Length)
        {
            throw new AssetException(file.Name, $"Shape {index} has no cells.");
        }

        bool[] occupiedCells = new bool[width * depth];
        for (int i = 0; i < occupiedCells.Length; i++)
        {
            // The file stores the rows from south to north
            int row = depth - 1 - i / width;
            int flags = file.Data[(int)cellsStart + row * width + i % width];
            occupiedCells[i] = (flags & OccupiedFlag) != 0;
        }

        return new BuildingShape(
            width,
            depth,
            anchorColumn: shape[AnchorXOffset] / AnchorUnitsPerCell,
            anchorRow: depth - 1 - shape[AnchorZOffset] / AnchorUnitsPerCell,
            occupiedCells);
    }
}
