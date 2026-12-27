using System.Numerics;

namespace Shamanlands.Assets.Models;

/// <summary>Triangles that share a texture. Three consecutive vertices form a triangle.</summary>
public sealed class ModelSurface
{
    /// <summary>Initializes the surface.</summary>
    public ModelSurface(
        IReadOnlyList<Vector3> positions,
        IReadOnlyList<Vector3> normals,
        IReadOnlyList<Vector2> textureCoordinates)
    {
        Positions = positions;
        Normals = normals;
        TextureCoordinates = textureCoordinates;
    }

    /// <summary>Gets the position of each vertex in cells. Y points up and Z points south.</summary>
    public IReadOnlyList<Vector3> Positions { get; }

    /// <summary>Gets the normal of each vertex.</summary>
    public IReadOnlyList<Vector3> Normals { get; }

    /// <summary>Gets the texture coordinates of each vertex from 0 to 1.</summary>
    public IReadOnlyList<Vector2> TextureCoordinates { get; }
}
