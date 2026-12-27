using Shamanlands.Assets;

namespace Shamanlands.Tests.Assets;

/// <summary>Temporary directory with fake files of the original game.</summary>
internal sealed class TemporaryInstallation : IDisposable
{
    /// <summary>Initializes an empty directory. Its name contains an umlaut on purpose.</summary>
    public TemporaryInstallation()
    {
        Directory = System.IO.Directory.CreateTempSubdirectory("shamanlands-ä-").FullName;
    }

    /// <summary>Gets the path of the directory.</summary>
    public string Directory { get; }

    /// <summary>Writes the files that identify an installation.</summary>
    public void WriteRequiredFiles(string subdirectory = "")
    {
        WriteFile(Path.Combine(subdirectory, "levels/levl2001.dat"), new byte[] { 1, 2 });
        WriteFile(Path.Combine(subdirectory, "data/VCONFIG0.DAT"), new byte[] { 1, 2 });
        WriteFile(Path.Combine(subdirectory, "objects/OBJS0-0.DAT"), new byte[] { 1, 2 });
    }

    /// <summary>Writes a file.</summary>
    public void WriteFile(string name, byte[] data)
    {
        string path = Path.Combine(Directory, name);
        System.IO.Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, data);
    }

    /// <summary>Opens the directory without checking its files.</summary>
    public GameInstallation Open()
    {
        return new GameInstallation(Directory);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        System.IO.Directory.Delete(Directory, recursive: true);
    }
}
