namespace Shamanlands.Assets.Themes;

/// <summary>Identifies a terrain theme by one character in its file names.</summary>
internal static class ThemeId
{
    private const string Ids = "0123456789abcdefghijklmnopqrstuvwxyz";

    /// <summary>Returns the character of a theme.</summary>
    public static char FromIndex(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, TerrainTheme.Count);
        return Ids[index];
    }
}
