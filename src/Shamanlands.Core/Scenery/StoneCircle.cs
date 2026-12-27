using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Scenery;

/// <summary>The circle of eight stones in which the shaman of a tribe is reborn.</summary>
public sealed class StoneCircle
{
    /// <summary>Ticks that a stone needs to rise.</summary>
    public const int RisingTicks = 15;

    /// <summary>Position of the stones relative to the center.</summary>
    public static readonly IReadOnlyList<Cell> StoneOffsets = new Cell[]
    {
        new Cell(-2, -2), new Cell(-3, 0), new Cell(-2, 2), new Cell(0, 3),
        new Cell(2, 2), new Cell(3, 0), new Cell(2, -2), new Cell(0, -3),
    };

    /// <summary>
    /// Ticks after the start of a level in which the stones begin to rise, in the order of <see cref="StoneOffsets"/>.
    /// Measured in the original.
    /// </summary>
    public static readonly IReadOnlyList<int> StoneTicks = new int[] { 38, 41, 42, 45, 46, 49, 50, 53 };

    /// <summary>Position of the people who pray around the shaman, relative to the center.</summary>
    public static readonly IReadOnlyList<Cell> WorshipperOffsets = new Cell[]
    {
        new Cell(-1, 0), new Cell(1, 0), new Cell(-1, -1), new Cell(1, 1),
        new Cell(1, -1), new Cell(-1, 1), new Cell(0, -1), new Cell(0, 1),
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
