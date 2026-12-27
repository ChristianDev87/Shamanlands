using Shamanlands.Core.Buildings;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Scenery;

namespace Shamanlands.Core.Terrain;

/// <summary>
/// Computes the shading values that the original uses to look up terrain colors. The formulas were derived from values
/// of three original maps.
/// </summary>
public sealed class TerrainShading
{
    private const int MaxValue = byte.MaxValue;
    private const int FlatShade = 128;
    private const int ObjectShadow = 96;
    private const int StoneShadow = 64;

    // One height step of the original in our units
    private const int UnitsPerStep = 4;

    private readonly Heightmap _heightmap;
    private readonly int[] _shadows;

    /// <summary>Initializes the shading of a heightmap with the shadows of objects.</summary>
    public TerrainShading(Heightmap heightmap, MapObjects objects)
    {
        _heightmap = heightmap;
        _shadows = new int[heightmap.Grid.CellCount];
        foreach (StoneCircle circle in objects.StoneCircles)
        {
            foreach (Cell offset in StoneCircle.StoneOffsets)
            {
                SetShadow(circle.Center + offset, StoneShadow);
            }
        }

        foreach (Building building in objects.Buildings)
        {
            foreach (Cell cell in building.Placement.Cells)
            {
                SetShadow(cell, ObjectShadow);
            }
        }

        foreach (Tree tree in objects.Trees)
        {
            SetShadow(tree.Cell, ObjectShadow);
        }
    }

    /// <summary>Returns the shade of a corner from 0 (bright) to 255 (dark). Flat terrain has 128.</summary>
    public int GetShade(Cell corner)
    {
        int right = GetHeight(corner + new Cell(1, 0));
        int above = GetHeight(corner + new Cell(0, -1));
        int gradient = right + above - 2 * GetHeight(corner);
        int shade = Math.Clamp(FlatShade + gradient * 17 / 40, 0, MaxValue);
        return Math.Min(shade + _shadows[_heightmap.Grid.GetIndex(corner)], MaxValue);
    }

    /// <summary>Returns the slope at a corner from 0 (flat) to 255, based on the four adjacent cells.</summary>
    public int GetSlope(Cell corner)
    {
        int range = GetRange(corner) + GetRange(corner + new Cell(-1, 0)) +
            GetRange(corner + new Cell(0, -1)) + GetRange(corner + new Cell(-1, -1));
        return Math.Clamp(range * 11 / 200, 0, MaxValue);
    }

    private void SetShadow(Cell cell, int shadow)
    {
        // The shadow belongs to the lower left corner of the cell
        _shadows[_heightmap.Grid.GetIndex(cell + new Cell(0, 1))] = shadow;
    }

    private int GetHeight(Cell corner)
    {
        return Math.Max(_heightmap.GetHeight(corner), 0) / UnitsPerStep;
    }

    private int GetRange(Cell cell)
    {
        return _heightmap.GetHeightRange(cell) / UnitsPerStep;
    }
}
