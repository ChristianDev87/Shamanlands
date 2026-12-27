using Shamanlands.Assets;
using FileAccess = Godot.FileAccess;

namespace Shamanlands.Client.Assets;

/// <summary>Stores the installation directory that was selected by the player.</summary>
internal static class InstallationSettings
{
    private const string SettingsFile = "user://original.txt";

    /// <summary>
    /// Opens the installation in the stored directory. Returns <see langword="null"/> if none is stored or if it does
    /// not contain the game anymore.
    /// </summary>
    public static GameInstallation? LoadInstallation()
    {
        string? directory = LoadDirectory();
        if (directory is null)
        {
            return null;
        }

        return GameInstallationLocator.Open(directory);
    }

    /// <summary>Stores the directory of an installation.</summary>
    public static void SaveInstallation(GameInstallation installation)
    {
        using FileAccess file = FileAccess.Open(SettingsFile, FileAccess.ModeFlags.Write);
        if (file is not null)
        {
            file.StoreString(installation.RootDirectory);
        }
    }

    private static string? LoadDirectory()
    {
        if (!FileAccess.FileExists(SettingsFile))
        {
            return null;
        }

        return FileAccess.GetFileAsString(SettingsFile).Trim();
    }
}
