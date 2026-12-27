namespace Shamanlands.Assets;

/// <summary>Content of an original game file.</summary>
public sealed class AssetFile
{
    /// <summary>Initializes the asset file.</summary>
    public AssetFile(string name, byte[] data)
    {
        Name = name;
        Data = data;
    }

    /// <summary>Gets the name relative to the installation directory.</summary>
    public string Name { get; }

    /// <summary>Gets the raw content.</summary>
    public byte[] Data { get; }
}
