namespace Shamanlands.Assets;

/// <summary>Read-only access to the files of an installed original game.</summary>
public sealed class GameInstallation
{
    // The original mixes upper and lower case in its file names, which matters on Linux
    private static readonly EnumerationOptions IgnoreCase = new EnumerationOptions
    {
        MatchCasing = MatchCasing.CaseInsensitive,
    };

    /// <summary>Initializes access to the installation in a directory.</summary>
    public GameInstallation(string directory)
    {
        RootDirectory = directory;
    }

    /// <summary>Gets the installation directory.</summary>
    public string RootDirectory { get; }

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

    /// <summary>Opens a large file for reading. The name is relative to the installation directory.</summary>
    /// <exception cref="AssetException">The file cannot be opened.</exception>
    public Stream OpenFile(string name)
    {
        try
        {
            return File.OpenRead(GetPath(name));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new AssetException(name, "The file cannot be opened.", exception);
        }
    }

    /// <summary>Returns the path of a file, regardless of upper and lower case.</summary>
    private string GetPath(string name)
    {
        string path = Path.Combine(RootDirectory, name);
        if (File.Exists(path))
        {
            return path;
        }

        string current = RootDirectory;
        foreach (string part in name.Split('/'))
        {
            if (!Directory.Exists(current))
            {
                return path;
            }

            string? match = Directory.EnumerateFileSystemEntries(current, part, IgnoreCase).FirstOrDefault();
            if (match is null)
            {
                return path;
            }

            current = match;
        }

        return current;
    }
}
