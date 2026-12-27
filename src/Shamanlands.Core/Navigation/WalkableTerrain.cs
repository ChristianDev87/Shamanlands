using Shamanlands.Core.Buildings;
using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Navigation;

/// <summary>Answers where people can walk on a map with buildings. The rules were measured in the original.</summary>
public sealed class WalkableTerrain
{
    /// <summary>Slope at which people would not move at all, in height units per cell.</summary>
    public const int SlopeLimit = 270 * 4;

    private const int UnitsPerCell = Heightmap.UnitsPerCell;
    private const int HalfCell = UnitsPerCell / 2;

    // P3CONST_WALK_ALT_DIFF2 of the original (384), converted to our units
    private const int MaxWalkableHeightRange = 384 * 4;

    // A straight line across steeper cells is not considered clear
    private const int MaxLineHeightRange = 400;
    private const int LineStepLength = 180;
    private const int LineClearance = 100;
    private const int ShortLineLength = 200;

    private static readonly Cell[] StraightSteps = { new Cell(-1, 0), new Cell(1, 0), new Cell(0, -1), new Cell(0, 1) };

    private readonly bool[] _isOccupied;

    /// <summary>Initializes the terrain with the occupied cells of the buildings.</summary>
    public WalkableTerrain(Heightmap heightmap, IReadOnlyList<Building> buildings)
    {
        Heightmap = heightmap;
        _isOccupied = new bool[heightmap.Grid.CellCount];
        foreach (Building building in buildings)
        {
            foreach (Cell cell in building.Placement.Cells)
            {
                _isOccupied[heightmap.Grid.GetIndex(cell)] = true;
            }
        }
    }

    /// <summary>Gets the terrain heights.</summary>
    public Heightmap Heightmap { get; }

    /// <summary>Gets the width of the map in units.</summary>
    public int MapWidth
    {
        get
        {
            return Heightmap.Grid.Size * UnitsPerCell;
        }
    }

    /// <summary>Returns the cell at a position on the map.</summary>
    public static Cell GetCell(int x, int y)
    {
        return new Cell(x / UnitsPerCell, y / UnitsPerCell);
    }

    /// <summary>Returns a position inside the map. Positions beyond the edge continue on the other side.</summary>
    public int Wrap(int position)
    {
        return position & (MapWidth - 1);
    }

    /// <summary>Returns a cell inside the map. Cells beyond the edge continue on the other side.</summary>
    public Cell Wrap(Cell cell)
    {
        int mask = Heightmap.Grid.Size - 1;
        return new Cell(cell.X & mask, cell.Y & mask);
    }

    /// <summary>Returns the shortest signed distance between two coordinates.</summary>
    public int GetOffset(int from, int to)
    {
        return Wrap(to - from + MapWidth / 2) - MapWidth / 2;
    }

    /// <summary>Returns whether a building stands on the cell.</summary>
    public bool IsOccupied(Cell cell)
    {
        return _isOccupied[Heightmap.Grid.GetIndex(cell)];
    }

    /// <summary>Returns whether the cell is dry and without a building.</summary>
    public bool IsFree(Cell cell)
    {
        return Heightmap.GetHeight(cell) > 0 && !IsOccupied(cell);
    }

    /// <summary>Returns whether people can stand anywhere on the cell.</summary>
    public bool HasFooting(Cell cell)
    {
        return !IsOccupied(cell) && Heightmap.IsWalkable(cell);
    }

    /// <summary>
    /// Returns whether people can stand at a position. A steep cell can have footing in some of its quarters.
    /// </summary>
    public bool HasFooting(int x, int y)
    {
        Cell cell = GetCell(x, y);
        return HasFooting(cell) || HasFooting(cell, x % UnitsPerCell >= HalfCell, y % UnitsPerCell >= HalfCell);
    }

    /// <summary>
    /// Returns whether people only leave the cell. Some of the original levels start with people inside of buildings or
    /// in shallow water.
    /// </summary>
    public bool IsTrapped(Cell cell)
    {
        return IsOccupied(cell) || !Heightmap.IsLand(cell);
    }

    /// <summary>Returns the cell itself or, if people can only leave it, the nearest cell with footing.</summary>
    public Cell FindExit(Cell cell)
    {
        const int Radius = 5;
        if (!IsTrapped(cell))
        {
            return cell;
        }

        Cell nearest = cell;
        int nearestDistance = int.MaxValue;
        for (int y = -Radius; y <= Radius; y++)
        {
            for (int x = -Radius; x <= Radius; x++)
            {
                int distance = x * x + y * y;
                if (distance < nearestDistance && HasFooting(cell + new Cell(x, y)))
                {
                    nearestDistance = distance;
                    nearest = cell + new Cell(x, y);
                }
            }
        }

        return nearest;
    }

    /// <summary>
    /// Returns whether people can walk to an adjacent cell. Cells without footing can only be left downhill.
    /// </summary>
    public bool CanStep(Cell from, Cell to)
    {
        return HasFooting(to) ||
            (IsFree(to) && Heightmap.IsSteep(from) && Heightmap.GetHeight(to) < Heightmap.GetHeight(from));
    }

    /// <summary>
    /// Returns whether people can walk diagonally out of a cell. They touch a quarter of both cells next to the way.
    /// </summary>
    public bool CanStepDiagonally(Cell from, Cell step)
    {
        return HasFooting(from + new Cell(step.X, 0), isRight: step.X < 0, isLower: step.Y > 0) &&
            HasFooting(from + new Cell(0, step.Y), isRight: step.X > 0, isLower: step.Y < 0);
    }

    /// <summary>Returns the slope in a direction, in height units per cell. Uphill is positive.</summary>
    /// <param name="cell">The cell.</param>
    /// <param name="directionX">Eastward part of the direction, which has the length <see cref="Direction.Length"/>.</param>
    /// <param name="directionY">Southward part of the direction.</param>
    public int GetSlope(Cell cell, int directionX, int directionY)
    {
        int topLeft = Math.Max(Heightmap.GetHeight(cell), 0);
        int topRight = Math.Max(Heightmap.GetHeight(cell + new Cell(1, 0)), 0);
        int bottomLeft = Math.Max(Heightmap.GetHeight(cell + new Cell(0, 1)), 0);
        int bottomRight = Math.Max(Heightmap.GetHeight(cell + new Cell(1, 1)), 0);
        int slopeX = (topRight - topLeft + bottomRight - bottomLeft) / 2;
        int slopeY = (bottomLeft - topLeft + bottomRight - topRight) / 2;
        return (slopeX * directionX + slopeY * directionY) / Direction.Length;
    }

    /// <summary>Returns the step in which people slide down from a steep cell, or (0, 0) if they stay.</summary>
    public Cell GetSlideStep(Cell cell)
    {
        Cell steepestStep = new Cell(0, 0);
        if (!Heightmap.IsSteep(cell))
        {
            return steepestStep;
        }

        int largestDrop = 0;
        foreach (Cell step in StraightSteps)
        {
            int drop = Heightmap.GetHeight(cell) - Heightmap.GetHeight(cell + step);
            if (drop > largestDrop && IsFree(cell + step))
            {
                largestDrop = drop;
                steepestStep = step;
            }
        }

        return steepestStep;
    }

    /// <summary>Returns whether people can walk straight between two positions without touching an obstacle.</summary>
    public bool IsLineClear(int fromX, int fromY, int toX, int toY)
    {
        int offsetX = GetOffset(fromX, toX);
        int offsetY = GetOffset(fromY, toY);
        int length = (int)IntMath.Sqrt((long)offsetX * offsetX + (long)offsetY * offsetY);
        if (length < ShortLineLength)
        {
            return true;
        }

        Cell start = GetCell(fromX, fromY);
        int stepCount = length / LineStepLength + 1;
        int sideX = -offsetY * LineClearance / length;
        int sideY = offsetX * LineClearance / length;
        for (int i = 1; i <= stepCount; i++)
        {
            int x = fromX + offsetX * i / stepCount;
            int y = fromY + offsetY * i / stepCount;
            if (!IsClear(start, Wrap(x + sideX), Wrap(y + sideY)) || !IsClear(start, Wrap(x - sideX), Wrap(y - sideY)))
            {
                return false;
            }
        }

        return true;
    }

    private bool IsClear(Cell start, int x, int y)
    {
        Cell cell = GetCell(x, y);
        return cell == start || (HasFooting(x, y) && Heightmap.GetHeightRange(cell) <= MaxLineHeightRange);
    }

    /// <summary>Returns whether a quarter of a cell has footing, which depends on its three nearest corners.</summary>
    private bool HasFooting(Cell cell, bool isRight, bool isLower)
    {
        int column = 0;
        int row = 0;
        if (isRight)
        {
            column = 1;
        }

        if (isLower)
        {
            row = 1;
        }

        int corner = Math.Max(Heightmap.GetHeight(cell + new Cell(column, row)), 0);
        int horizontal = Math.Max(Heightmap.GetHeight(cell + new Cell(1 - column, row)), 0);
        int vertical = Math.Max(Heightmap.GetHeight(cell + new Cell(column, 1 - row)), 0);
        int highest = Math.Max(corner, Math.Max(horizontal, vertical));
        int lowest = Math.Min(corner, Math.Min(horizontal, vertical));
        return !IsOccupied(cell) && Heightmap.IsLand(cell) && highest - lowest <= MaxWalkableHeightRange;
    }
}
