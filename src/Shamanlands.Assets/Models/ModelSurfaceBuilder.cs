using System.Numerics;

namespace Shamanlands.Assets.Models;

/// <summary>Builds a surface from flat faces with three or four corners.</summary>
internal sealed class ModelSurfaceBuilder
{
    private readonly List<Vector3> _positions = new List<Vector3>();
    private readonly List<Vector3> _normals = new List<Vector3>();
    private readonly List<Vector2> _textureCoordinates = new List<Vector2>();

    /// <summary>Adds a face. Its corners are clockwise as seen from outside.</summary>
    public void AddFace(Vector3[] corners, Vector2[] textureCoordinates)
    {
        for (int i = 2; i < corners.Length; i++)
        {
            Vector3 normal = GetNormal(corners[0], corners[i - 1], corners[i]);
            AddVertex(corners[0], normal, textureCoordinates[0]);
            AddVertex(corners[i - 1], normal, textureCoordinates[i - 1]);
            AddVertex(corners[i], normal, textureCoordinates[i]);
        }
    }

    /// <summary>Creates the surface.</summary>
    public ModelSurface Build()
    {
        return new ModelSurface(_positions, _normals, _textureCoordinates);
    }

    private void AddVertex(Vector3 position, Vector3 normal, Vector2 textureCoordinate)
    {
        _positions.Add(position);
        _normals.Add(normal);
        _textureCoordinates.Add(textureCoordinate);
    }

    private static Vector3 GetNormal(Vector3 first, Vector3 second, Vector3 third)
    {
        Vector3 normal = Vector3.Cross(third - first, second - first);
        if (normal == Vector3.Zero)
        {
            return Vector3.UnitY;
        }

        return Vector3.Normalize(normal);
    }
}
