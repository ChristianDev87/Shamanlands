namespace Shamanlands.Assets.Models;

/// <summary>The three files that contain a set of models.</summary>
public sealed class ModelBank
{
    /// <summary>Initializes the model bank.</summary>
    public ModelBank(AssetFile objects, AssetFile faces, AssetFile points)
    {
        Objects = objects;
        Faces = faces;
        Points = points;
    }

    /// <summary>Gets the list of models (OBJS).</summary>
    public AssetFile Objects { get; }

    /// <summary>Gets the faces of all models (FACS).</summary>
    public AssetFile Faces { get; }

    /// <summary>Gets the points of all models (PNTS).</summary>
    public AssetFile Points { get; }
}
