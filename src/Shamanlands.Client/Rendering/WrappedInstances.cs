using Godot;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates several instances of meshes because the map wraps around at its edges.</summary>
internal static class WrappedInstances
{
    // The curvature in the vertex shader moves vertices out of their bounding boxes
    private const float CurvatureCullMargin = 800;

    /// <summary>Adds the instances of a single mesh to a node.</summary>
    public static void Add(Node3D parent, Mesh mesh, Vector3 position, int mapSize)
    {
        foreach (Vector3 offset in GetOffsets(mapSize))
        {
            parent.AddChild(new MeshInstance3D
            {
                Mesh = mesh,
                Position = position + offset,
                ExtraCullMargin = CurvatureCullMargin,
            });
        }
    }

    /// <summary>Adds the instances of a mesh that is used at many places to a node.</summary>
    public static void Add(Node3D parent, Mesh mesh, IReadOnlyList<Transform3D> transforms, int mapSize)
    {
        Add(parent, CreateMultiMesh(mesh, transforms, customData: null), mapSize);
    }

    /// <summary>Adds the instances of a mesh with additional shader data for each instance to a node.</summary>
    public static void Add(
        Node3D parent, Mesh mesh, IReadOnlyList<Transform3D> transforms, IReadOnlyList<Color> customData, int mapSize)
    {
        Add(parent, CreateMultiMesh(mesh, transforms, customData), mapSize);
    }

    /// <summary>Adds a mesh with instances that are managed by the caller to a node.</summary>
    public static void Add(Node3D parent, MultiMesh multiMesh, int mapSize)
    {
        foreach (Vector3 offset in GetOffsets(mapSize))
        {
            parent.AddChild(new MultiMeshInstance3D
            {
                Multimesh = multiMesh,
                Position = offset,
                ExtraCullMargin = CurvatureCullMargin,
            });
        }
    }

    private static MultiMesh CreateMultiMesh(
        Mesh mesh, IReadOnlyList<Transform3D> transforms, IReadOnlyList<Color>? customData)
    {
        // The formats can only be changed while there are no instances
        MultiMesh multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseCustomData = customData is not null,
            Mesh = mesh,
        };
        multiMesh.InstanceCount = transforms.Count;
        for (int i = 0; i < transforms.Count; i++)
        {
            multiMesh.SetInstanceTransform(i, transforms[i]);
            if (customData is not null)
            {
                multiMesh.SetInstanceCustomData(i, customData[i]);
            }
        }

        return multiMesh;
    }

    private static List<Vector3> GetOffsets(int mapSize)
    {
        List<Vector3> offsets = new List<Vector3>();
        int repeatCount = (int)MathF.Ceiling(DrawDistance.Maximum / mapSize);
        for (int row = -repeatCount; row <= repeatCount; row++)
        {
            for (int column = -repeatCount; column <= repeatCount; column++)
            {
                offsets.Add(new Vector3(column, 0, row) * mapSize);
            }
        }

        return offsets;
    }
}
