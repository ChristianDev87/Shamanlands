using Godot;
using Shamanlands.Core;
using GodotArray = Godot.Collections.Array;

namespace Shamanlands.View;

/// <summary>
/// Turns the ground into square patches of triangles, so that the graphics card can leave out what is not in sight.
/// </summary>
internal sealed class GroundMesh(Terrain terrain, Material material)
{
    /// <summary>Cells per side of a patch.</summary>
    public const int PatchCells = 64;

    private const int PatchPoints = PatchCells + 1;

    // The sea floor of the original lies exactly at sea level. It has to be lower, otherwise it hides the water
    private const float SeaFloor = -0.1f;

    private static readonly int[] Triangles = PatchTriangles();

    /// <summary>Height of a corner in the measure of the display, where a cell is 1 wide.</summary>
    public static float HeightInView(int height) => (float)height / Terrain.CellSize;

    /// <summary>The same for ground that may lie under water.</summary>
    public static float GroundInView(int height) =>
        height > 0 ? HeightInView(height) : Math.Min(HeightInView(height), SeaFloor);

    /// <summary>The patch whose upper left corner is this one. Its own points begin at zero.</summary>
    public ArrayMesh Patch(Cell corner)
    {
        var points = new Vector3[PatchPoints * PatchPoints];
        var normals = new Vector3[points.Length];
        for (int y = 0; y < PatchPoints; y++)
        {
            for (int x = 0; x < PatchPoints; x++)
            {
                Cell cell = corner + new Cell(x, y);
                points[y * PatchPoints + x] = new Vector3(x, GroundInView(terrain.Height(cell)), y);
                normals[y * PatchPoints + x] = NormalAt(cell);
            }
        }

        var surface = new GodotArray();
        surface.Resize((int)Mesh.ArrayType.Max);
        surface[(int)Mesh.ArrayType.Vertex] = points;
        surface[(int)Mesh.ArrayType.Normal] = normals;
        surface[(int)Mesh.ArrayType.Index] = Triangles;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);
        mesh.SurfaceSetMaterial(0, material);
        return mesh;
    }

    // Points away from the ground, from the heights of the four neighbours
    private Vector3 NormalAt(Cell corner)
    {
        float west = HeightInView(terrain.Height(corner + new Cell(-1, 0)));
        float east = HeightInView(terrain.Height(corner + new Cell(1, 0)));
        float north = HeightInView(terrain.Height(corner + new Cell(0, -1)));
        float south = HeightInView(terrain.Height(corner + new Cell(0, 1)));
        return new Vector3(west - east, 2, north - south).Normalized();
    }

    // Two triangles per cell, as numbers of their points
    private static int[] PatchTriangles()
    {
        var triangles = new List<int>();
        for (int y = 0; y < PatchCells; y++)
        {
            for (int x = 0; x < PatchCells; x++)
            {
                int first = y * PatchPoints + x;
                int below = first + PatchPoints;
                triangles.AddRange([first, first + 1, below, first + 1, below + 1, below]);
            }
        }

        return [.. triangles];
    }
}
