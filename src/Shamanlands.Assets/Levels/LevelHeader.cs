namespace Shamanlands.Assets.Levels;

/// <summary>Metadata of an original level.</summary>
public sealed class LevelHeader
{
    /// <summary>Initializes the level header.</summary>
    public LevelHeader(int themeIndex, StartCamera? startCamera)
    {
        ThemeIndex = themeIndex;
        StartCamera = startCamera;
    }

    /// <summary>Gets the index of the terrain theme.</summary>
    public int ThemeIndex { get; }

    /// <summary>Gets the initial camera, or <see langword="null"/> to start at the shaman.</summary>
    public StartCamera? StartCamera { get; }
}
