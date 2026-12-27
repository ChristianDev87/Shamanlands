namespace Shamanlands.Original;

/// <summary>The bought game on this computer. It is only read, never changed.</summary>
public sealed class Installation
{
    // Tools that unpack the installer of GOG put the game in here
    private const string UnpackedFolder = "app";

    // Where the game is when nothing is noted, relative to the root of the drive
    private static readonly string[] UsualFolders =
    [
        "/GOG Games/Populous - The Beginning",
        "/Program Files (x86)/GOG Galaxy/Games/Populous - The Beginning",
        "/Program Files (x86)/Bullfrog/Populous",
    ];

    // If these are there, it is the right game
    private static readonly string[] NeededFiles =
        ["levels/levl2001.dat", "data/VCONFIG0.DAT", "objects/OBJS0-0.DAT"];

    private readonly string _folder;

    private Installation(string folder)
    {
        _folder = folder;
    }

    /// <summary>
    /// Looks where GOG has noted it and in the usual folders. Nothing if it is not installed.
    /// </summary>
    public static Installation? Find()
    {
        string? noted = WindowsRegistry.FolderNotedByGog();
        IEnumerable<string> folders = noted is null ? UsualFolders : UsualFolders.Prepend(noted);
        return folders.Select(InFolder).FirstOrDefault(found => found is not null);
    }

    /// <summary>
    /// For everyone who has it somewhere else or has only unpacked the installer. Nothing if it is not in there.
    /// </summary>
    public static Installation? InFolder(string folder)
    {
        string[] places = [folder, Path.Combine(folder, UnpackedFolder)];
        string? place = places.FirstOrDefault(IsOriginal);
        return place is null ? null : new Installation(place);
    }

    /// <summary>The whole content of a file, for example "levels/levl2001.dat".</summary>
    /// <exception cref="OriginalFileException">The file cannot be read.</exception>
    public byte[] Read(string name)
    {
        try
        {
            return File.ReadAllBytes(Path.Combine(_folder, name));
        }
        catch (Exception reason) when (reason is IOException or UnauthorizedAccessException)
        {
            throw new OriginalFileException($"Datei des Originals fehlt oder ist nicht lesbar: {name}", reason);
        }
    }

    private static bool IsOriginal(string folder) =>
        NeededFiles.All(file => File.Exists(Path.Combine(folder, file)));
}
