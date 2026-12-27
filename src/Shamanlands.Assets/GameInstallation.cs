namespace Shamanlands.Assets;

/// <summary>Read-only access to the files of an installed original game.</summary>
public sealed class GameInstallation
{
    private readonly string _directory;

    /// <summary>Initializes access to the installation in a directory.</summary>
    public GameInstallation(string directory)
    {
        _directory = directory;
    }

    /// <summary>Returns whether a file exists. The name is relative to the installation directory.</summary>
    public bool FileExists(string name)
    {
        return File.Exists(GetPath(name));
    }

    /// <summary>Reads a file. The name is relative to the installation directory.</summary>
    /// <exception cref="AssetException">The file cannot be read.</exception>
    public AssetFile ReadFile(string name)
    {
        try
        {
            return new AssetFile(name, File.ReadAllBytes(GetPath(name)));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new AssetException(name, "The file cannot be read.", exception);
        }
    }

    private string GetPath(string name)
    {
        return Path.Combine(_directory, name);
    }
}
