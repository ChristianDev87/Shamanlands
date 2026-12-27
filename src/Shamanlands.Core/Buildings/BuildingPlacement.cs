using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.Buildings;

/// <summary>Position, rotation and occupied cells of a building.</summary>
public sealed class BuildingPlacement
{
    /// <summary>Initializes the placement.</summary>
    public BuildingPlacement(int x, int y, int rotation, IReadOnlyList<Cell> cells)
    {
        X = x;
        Y = y;
        Rotation = rotation;
        Cells = cells;
    }

    /// <summary>Gets the X position of the model origin in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int X { get; }

    /// <summary>Gets the Y position of the model origin in <see cref="Heightmap.UnitsPerCell"/>.</summary>
    public int Y { get; }

    /// <summary>
    /// Gets the rotation in quarter turns, counterclockwise as seen from above. The door faces south at rotation 0.
    /// </summary>
    public int Rotation { get; }

    /// <summary>Gets the occupied cells. They may lie outside the grid and have to be wrapped.</summary>
    public IReadOnlyList<Cell> Cells { get; }
}
