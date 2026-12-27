using Godot;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates several instances of a mesh because the map wraps around at its edges.</summary>
internal static class WrappedInstances
{
    // The curvature in the vertex shader moves vertices out of their bounding boxes
    private const float CurvatureCullMargin = 800;

    /// <summary>Adds the instances to a node.</summary>
    public static void Add(Node3D parent, Mesh mesh, Transform3D transform, int mapSize)
    {
        int repeatCount = (int)MathF.Ceiling(DrawDistance.Maximum / mapSize);
        for (int row = -repeatCount; row <= repeatCount; row++)
        {
            for (int column = -repeatCount; column <= repeatCount; column++)
            {
                Vector3 position = transform.Origin + new Vector3(column, 0, row) * mapSize;
                parent.AddChild(new MeshInstance3D
                {
                    Mesh = mesh,
                    Transform = new Transform3D(transform.Basis, position),
                    ExtraCullMargin = CurvatureCullMargin,
                });
            }
        }
    }
}
