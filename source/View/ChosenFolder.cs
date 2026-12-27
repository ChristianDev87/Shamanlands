using Shamanlands.Original;

namespace Shamanlands.View;

/// <summary>Remembers the folder in which the player has the original.</summary>
internal static class ChosenFolder
{
    // Godot puts it into the personal folder of the player
    private const string Note = "user://original.txt";

    /// <summary>
    /// The original in the folder that was chosen at some time, otherwise wherever it is usually installed.
    /// </summary>
    public static Installation? FindOriginal()
    {
        Installation? chosen = Godot.FileAccess.FileExists(Note)
            ? Installation.InFolder(Godot.FileAccess.GetFileAsString(Note).Trim())
            : null;
        return chosen ?? Installation.Find();
    }

    /// <summary>
    /// Takes the original from this folder from now on, also after the next start. Nothing if it is not in there, then
    /// the choice before stays.
    /// </summary>
    public static Installation? Choose(string folder)
    {
        var chosen = Installation.InFolder(folder);
        if (chosen is not null)
        {
            using var note = Godot.FileAccess.Open(Note, Godot.FileAccess.ModeFlags.Write);
            note?.StoreString(folder);
        }

        return chosen;
    }
}
