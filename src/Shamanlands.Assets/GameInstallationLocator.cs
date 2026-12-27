using Microsoft.Win32;

namespace Shamanlands.Assets;

/// <summary>Finds the installation of the original game.</summary>
public static class GameInstallationLocator
{
    private const string GogRegistryKey = @"SOFTWARE\GOG.com\Games\1207659027";

    // Subdirectory that is created by tools that extract the GOG installer
    private const string ExtractedInstallerDirectory = "app";

    private static readonly string[] DefaultDirectories =
    {
        "/GOG Games/Populous - The Beginning",
        "/Program Files (x86)/GOG Galaxy/Games/Populous - The Beginning",
        "/Program Files (x86)/Bullfrog/Populous",
    };

    private static readonly string[] RequiredFiles = { "levels/levl2001.dat", "data/VCONFIG0.DAT", "objects/OBJS0-0.DAT" };

    /// <summary>
    /// Searches the directory registered by GOG and the default directories. The result is only a suggestion for the
    /// player, because other installers use other places. Returns <see langword="null"/> if nothing was found.
    /// </summary>
    public static GameInstallation? Find()
    {
        string? gogDirectory = GetGogDirectory();
        if (gogDirectory is not null && Open(gogDirectory) is GameInstallation gogInstallation)
        {
            return gogInstallation;
        }

        foreach (string directory in DefaultDirectories)
        {
            if (Open(directory) is GameInstallation installation)
            {
                return installation;
            }
        }

        return null;
    }

    /// <summary>
    /// Opens the installation in a directory. Returns <see langword="null"/> if it does not contain the game.
    /// </summary>
    public static GameInstallation? Open(string directory)
    {
        string extractedDirectory = Path.Combine(directory, ExtractedInstallerDirectory);
        if (ContainsGame(directory))
        {
            return new GameInstallation(directory);
        }

        if (ContainsGame(extractedDirectory))
        {
            return new GameInstallation(extractedDirectory);
        }

        return null;
    }

    private static bool ContainsGame(string directory)
    {
        GameInstallation installation = new GameInstallation(directory);
        return RequiredFiles.All(installation.FileExists);
    }

    private static string? GetGogDirectory()
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        using RegistryKey localMachine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
        using RegistryKey? key = localMachine.OpenSubKey(GogRegistryKey);
        if (key is null)
        {
            return null;
        }

        return key.GetValue("path") as string;
    }
}
