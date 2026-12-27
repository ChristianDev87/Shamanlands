using Shamanlands.Core.Buildings;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Scenery;

/// <summary>
/// Flattens the terrain below stone circles. The original flattens only the inner cells, so that some stones stand on a
/// slope. Here the flat area reaches below all stones.
/// </summary>
public static class StoneCircleLeveler
{
    // The largest height difference next to the flat area, so that units can still walk onto it
    private const int MaxBorderStep = 1382;

    // Corners up to this distance from the center cell are changed
    private const int Radius = 4;

    // Heights without a measured value are rounded to this step
    private const int HeightStep = 256;

    /// <summary>Returns the height for a circle on a map that does not define one.</summary>
    public static int ChooseHeight(Heightmap heightmap, Cell center)
    {
        int sum = heightmap.GetHeight(center) + heightmap.GetHeight(center + new Cell(1, 0)) +
            heightmap.GetHeight(center + new Cell(0, 1)) + heightmap.GetHeight(center + new Cell(1, 1));
        int height = (sum / 4 + HeightStep / 2) / HeightStep * HeightStep;
        return Math.Max(height, HeightStep);
    }

    /// <summary>Returns a copy of the heightmap with flat terrain below the circles.</summary>
    public static Heightmap Apply(
        Heightmap heightmap, IReadOnlyList<StoneCircle> circles, IReadOnlyList<Building> buildings)
    {
        Grid grid = heightmap.Grid;
        int[] heights = heightmap.Heights.ToArray();
        bool[] isBelowBuilding = FindCornersBelowBuildings(grid, buildings);
        foreach (StoneCircle circle in circles)
        {
            for (int y = -Radius; y <= Radius + 1; y++)
            {
                for (int x = -Radius; x <= Radius + 1; x++)
                {
                    int longDistance = Math.Max(GetDistance(x), GetDistance(y));
                    int shortDistance = Math.Min(GetDistance(x), GetDistance(y));
                    int index = grid.GetIndex(circle.Center + new Cell(x, y));

                    // As in the original, the inner cells are always flattened
                    bool isInner = longDistance <= 2 && shortDistance <= 1;
                    if (isInner || !isBelowBuilding[index])
                    {
                        heights[index] = GetNewHeight(heights[index], circle.Height, longDistance, shortDistance);
                    }
                }
            }
        }

        return new Heightmap(grid, heights);
    }

    private static int GetNewHeight(int height, int circleHeight, int longDistance, int shortDistance)
    {
        if (longDistance <= 2 || (longDistance == 3 && shortDistance <= 1))
        {
            return circleHeight;
        }

        bool isBorder = longDistance <= 3 || shortDistance <= 2;
        if (!isBorder || height <= 0)
        {
            return height;
        }

        return Math.Clamp(height, circleHeight - MaxBorderStep, circleHeight + MaxBorderStep);
    }

    /// <summary>Returns the distance of a corner from the center cell along one axis.</summary>
    private static int GetDistance(int offset)
    {
        return Math.Max(Math.Max(-offset, offset - 1), 0);
    }

    private static bool[] FindCornersBelowBuildings(Grid grid, IReadOnlyList<Building> buildings)
    {
        bool[] corners = new bool[grid.CellCount];
        foreach (Building building in buildings)
        {
            foreach (Cell cell in building.Placement.Cells)
            {
                corners[grid.GetIndex(cell)] = true;
                corners[grid.GetIndex(cell + new Cell(1, 0))] = true;
                corners[grid.GetIndex(cell + new Cell(0, 1))] = true;
                corners[grid.GetIndex(cell + new Cell(1, 1))] = true;
            }
        }

        return corners;
    }
}
