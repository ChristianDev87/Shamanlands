using Microsoft.Win32;

namespace Shamanlands.Original;

/// <summary>What Windows has noted about the original.</summary>
internal static class WindowsRegistry
{
    private const string GogKey = @"SOFTWARE\GOG.com\Games\1207659027";

    /// <summary>Where GOG has installed the original. Nothing on other systems.</summary>
    public static string? FolderNotedByGog()
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        // GOG uses the part for programs with 32 bits
        using var allUsers = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
        using RegistryKey? game = allUsers.OpenSubKey(GogKey);
        return game?.GetValue("path") as string;
    }
}
