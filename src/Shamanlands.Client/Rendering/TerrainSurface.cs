using Godot;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>Computes heights on the surface of the terrain mesh.</summary>
internal sealed class TerrainSurface
{
    private readonly Heightmap _heightmap;

    /// <summary>Initializes the surface of a heightmap.</summary>
    public TerrainSurface(Heightmap heightmap)
    {
        _heightmap = heightmap;
    }

    /// <summary>Returns the height at a position on the map in cells.</summary>
    public float GetHeight(float x, float y)
    {
        Cell cell = new Cell(Mathf.FloorToInt(x), Mathf.FloorToInt(y));
        float u = x - cell.X;
        float v = y - cell.Y;
        float topRight = GetCornerHeight(cell + new Cell(1, 0));
        float bottomLeft = GetCornerHeight(cell + new Cell(0, 1));

        // The mesh splits each cell between these two corners
        if (u + v < 1)
        {
            float topLeft = GetCornerHeight(cell);
            return topLeft + u * (topRight - topLeft) + v * (bottomLeft - topLeft);
        }

        float bottomRight = GetCornerHeight(cell + new Cell(1, 1));
        return bottomRight + (1 - u) * (bottomLeft - bottomRight) + (1 - v) * (topRight - bottomRight);
    }

    /// <summary>Returns the transform of an object in the center of a cell.</summary>
    public Transform3D GetTransform(Cell cell, float angle)
    {
        float x = cell.X + 0.5f;
        float z = cell.Y + 0.5f;
        return new Transform3D(new Basis(Vector3.Up, angle), new Vector3(x, GetHeight(x, z), z));
    }

    private float GetCornerHeight(Cell corner)
    {
        return (float)Math.Max(_heightmap.GetHeight(corner), 0) / Heightmap.UnitsPerCell;
    }
}
