namespace Shamanlands.Assets.Buildings;

/// <summary>Floor plan of a building in one rotation, including a border of free cells.</summary>
public sealed class BuildingShape
{
    /// <summary>Initializes the shape.</summary>
    public BuildingShape(int width, int depth, int anchorColumn, int anchorRow, IReadOnlyList<bool> occupiedCells)
    {
        Width = width;
        Depth = depth;
        AnchorColumn = anchorColumn;
        AnchorRow = anchorRow;
        OccupiedCells = occupiedCells;
    }

    /// <summary>Gets the number of columns.</summary>
    public int Width { get; }

    /// <summary>Gets the number of rows.</summary>
    public int Depth { get; }

    /// <summary>Gets the column that lies on the cell of the building.</summary>
    public int AnchorColumn { get; }

    /// <summary>Gets the row that lies on the cell of the building.</summary>
    public int AnchorRow { get; }

    /// <summary>Gets whether the building occupies a cell, row by row from north to south.</summary>
    public IReadOnlyList<bool> OccupiedCells { get; }
}
