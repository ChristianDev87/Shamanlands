using Shamanlands.Core.Buildings;

namespace Shamanlands.Core.Terrain;

/// <summary>
/// Computes the shading values that the original uses to look up terrain colors. The formulas were derived from values
/// of three original maps.
/// </summary>
public sealed class TerrainShading
{
    private const int MaxValue = byte.MaxValue;
    private const int FlatShade = 128;
    private const int BuildingShadow = 96;

    // One height step of the original in our units
    private const int UnitsPerStep = 4;

    private readonly Heightmap _heightmap;
    private readonly bool[] _isInShadow;

    /// <summary>Initializes the shading of a heightmap with buildings.</summary>
    public TerrainShading(Heightmap heightmap, IReadOnlyList<Building> buildings)
    {
        _heightmap = heightmap;
        _isInShadow = new bool[heightmap.Grid.CellCount];
        foreach (Building building in buildings)
        {
            foreach (Cell cell in building.Placement.Cells)
            {
                // The shadow belongs to the lower left corner of the cell
                _isInShadow[heightmap.Grid.GetIndex(cell + new Cell(0, 1))] = true;
            }
        }
    }

    /// <summary>Returns the shade of a corner from 0 (bright) to 255 (dark). Flat terrain has 128.</summary>
    public int GetShade(Cell corner)
    {
        int right = GetHeight(corner + new Cell(1, 0));
        int above = GetHeight(corner + new Cell(0, -1));
        int gradient = right + above - 2 * GetHeight(corner);
        int shade = Math.Clamp(FlatShade + gradient * 17 / 40, 0, MaxValue);
        if (_isInShadow[_heightmap.Grid.GetIndex(corner)])
        {
            shade = Math.Min(shade + BuildingShadow, MaxValue);
        }

        return shade;
    }

    /// <summary>Returns the slope at a corner from 0 (flat) to 255, based on the four adjacent cells.</summary>
    public int GetSlope(Cell corner)
    {
        int range = GetRange(corner) + GetRange(corner + new Cell(-1, 0)) +
            GetRange(corner + new Cell(0, -1)) + GetRange(corner + new Cell(-1, -1));
        return Math.Clamp(range * 11 / 200, 0, MaxValue);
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
