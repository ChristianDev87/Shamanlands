using Shamanlands.Core.Buildings;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Scenery;

/// <summary>
/// Flattens the terrain below stone circles tick by tick, from the inside to the outside. The original flattens only the
/// inner cells, so that some stones stand on a slope. Here the flat area reaches below all stones.
/// </summary>
public sealed class StoneCircleLeveler
{
    /// <summary>First tick in which the terrain moves, measured in the original.</summary>
    public const int FirstTick = 18;

    /// <summary>Tick in which the terrain is finished.</summary>
    public const int LastTick = 34;

    // The largest height difference next to the flat area, so that units can still walk onto it
    private const int MaxBorderStep = 1382;

    // Corners up to this distance from the center cell are changed
    private const int Radius = 4;

    // Measured in the original
    private const int MaxChangePerTick = 512;
    private const int TicksPerRing = 3;

    private const int FirstBorderTick = 30;

    private readonly Heightmap _heightmap;
    private readonly bool[] _isBelowBuilding;

    /// <summary>Initializes the leveler.</summary>
    public StoneCircleLeveler(Heightmap heightmap, IReadOnlyList<Building> buildings)
    {
        _heightmap = heightmap;
        _isBelowBuilding = FindCornersBelowBuildings(heightmap.Grid, buildings);
    }

    /// <summary>Moves the terrain of a circle by one tick.</summary>
    public void Update(StoneCircle circle, int tick)
    {
        if (tick < FirstTick || tick > LastTick)
        {
            return;
        }

        for (int y = -Radius; y <= Radius + 1; y++)
        {
            for (int x = -Radius; x <= Radius + 1; x++)
            {
                int longDistance = Math.Max(GetDistance(x), GetDistance(y));
                int shortDistance = Math.Min(GetDistance(x), GetDistance(y));
                Cell corner = circle.Center + new Cell(x, y);

                // As in the original, the inner cells are always flattened
                bool isInner = longDistance <= 2 && shortDistance <= 1;
                if (isInner || !_isBelowBuilding[_heightmap.Grid.GetIndex(corner)])
                {
                    UpdateCorner(corner, circle.Height, longDistance, shortDistance, tick);
                }
            }
        }
    }

    private void UpdateCorner(Cell corner, int circleHeight, int longDistance, int shortDistance, int tick)
    {
        bool isFlat = longDistance <= 2 || (longDistance == 3 && shortDistance <= 1);
        int firstTick = FirstBorderTick;
        if (isFlat)
        {
            firstTick = FirstTick + longDistance * TicksPerRing + Math.Min(shortDistance, 2);
        }

        int height = _heightmap.GetHeight(corner);
        int change = GetFinalHeight(height, circleHeight, longDistance, shortDistance) - height;
        if (change == 0 || tick < firstTick)
        {
            return;
        }

        if (tick < LastTick)
        {
            change = Math.Clamp(change, -MaxChangePerTick, MaxChangePerTick);
        }

        _heightmap.SetHeight(corner, height + change);
    }

    private static int GetFinalHeight(int height, int circleHeight, int longDistance, int shortDistance)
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
