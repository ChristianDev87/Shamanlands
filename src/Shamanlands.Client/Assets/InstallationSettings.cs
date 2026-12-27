using Shamanlands.Assets;
using FileAccess = Godot.FileAccess;

namespace Shamanlands.Client.Assets;

/// <summary>Stores the installation directory that was selected by the player.</summary>
internal static class InstallationSettings
{
    private const string SettingsFile = "user://original.txt";

    /// <summary>
    /// Opens the installation in the stored directory, or searches the default directories if it is not available.
    /// </summary>
    public static GameInstallation? FindInstallation()
    {
        string? directory = LoadDirectory();
        if (directory is not null)
        {
            GameInstallation? installation = GameInstallationLocator.Open(directory);
            if (installation is not null)
            {
                return installation;
            }
        }

        return GameInstallationLocator.Find();
    }

    /// <summary>Stores the installation directory.</summary>
    public static void SaveDirectory(string directory)
    {
        using FileAccess file = FileAccess.Open(SettingsFile, FileAccess.ModeFlags.Write);
        if (file is not null)
        {
            file.StoreString(directory);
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
