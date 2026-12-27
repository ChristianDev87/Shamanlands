using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Scenery;

/// <summary>The circle of eight stones in which the shaman of a tribe is reborn.</summary>
public sealed class StoneCircle
{
    /// <summary>Position of the stones relative to the center.</summary>
    public static readonly IReadOnlyList<Cell> StoneOffsets = new Cell[]
    {
        new Cell(-2, -2), new Cell(-3, 0), new Cell(-2, 2), new Cell(0, 3),
        new Cell(2, 2), new Cell(3, 0), new Cell(2, -2), new Cell(0, -3),
    };

    /// <summary>Initializes the stone circle.</summary>
    public StoneCircle(int tribe, Cell center, int height)
    {
        Tribe = tribe;
        Center = center;
        Height = height;
    }

    /// <summary>Gets the tribe index.</summary>
    public int Tribe { get; }

    /// <summary>Gets the cell in the center.</summary>
    public Cell Center { get; }

    /// <summary>Gets the height of the flat terrain below the circle in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int Height { get; }
}
