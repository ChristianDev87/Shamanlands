using Godot;
using Shamanlands.Core.Terrain;
using GodotArray = Godot.Collections.Array;

namespace Shamanlands.Client.Rendering;

/// <summary>Builds the terrain mesh in chunks, so that Godot can cull invisible parts.</summary>
internal sealed class TerrainMeshBuilder
{
    /// <summary>Cells per side of a chunk.</summary>
    public const int ChunkSize = 64;

    private const int VerticesPerSide = ChunkSize + 1;

    private static readonly int[] ChunkIndices = CreateChunkIndices();

    private readonly Heightmap _heightmap;
    private readonly Material _material;

    /// <summary>Initializes the builder.</summary>
    public TerrainMeshBuilder(Heightmap heightmap, Material material)
    {
        _heightmap = heightmap;
        _material = material;
    }

    /// <summary>
    /// Builds the chunk with the given upper left cell and replaces the content of the mesh. The vertices are relative to
    /// this cell.
    /// </summary>
    public void BuildChunk(ArrayMesh mesh, Cell origin)
    {
        GodotArray surface = new GodotArray();
        surface.Resize((int)Mesh.ArrayType.Max);
        surface[(int)Mesh.ArrayType.Vertex] = CreateVertices(origin);
        surface[(int)Mesh.ArrayType.Index] = ChunkIndices;

        mesh.ClearSurfaces();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);
        mesh.SurfaceSetMaterial(0, _material);
    }

    private Vector3[] CreateVertices(Cell origin)
    {
        Vector3[] vertices = new Vector3[VerticesPerSide * VerticesPerSide];
        for (int y = 0; y < VerticesPerSide; y++)
        {
            for (int x = 0; x < VerticesPerSide; x++)
            {
                int height = Math.Max(_heightmap.GetHeight(origin + new Cell(x, y)), 0);
                vertices[y * VerticesPerSide + x] = new Vector3(x, (float)height / Heightmap.UnitsPerCell, y);
            }
        }

        return vertices;
    }

    private static int[] CreateChunkIndices()
    {
        List<int> indices = new List<int>();
        for (int y = 0; y < ChunkSize; y++)
        {
            for (int x = 0; x < ChunkSize; x++)
            {
                int topLeft = y * VerticesPerSide + x;
                int topRight = topLeft + 1;
                int bottomLeft = topLeft + VerticesPerSide;
                int bottomRight = bottomLeft + 1;

                indices.Add(topLeft);
                indices.Add(topRight);
                indices.Add(bottomLeft);

                indices.Add(topRight);
                indices.Add(bottomRight);
                indices.Add(bottomLeft);
            }
        }

        return indices.ToArray();
    }
}
