using Shamanlands.Core.MapGeneration;

namespace Shamanlands.Game;

/// <summary>Everything that is needed to start a game.</summary>
public sealed class Level
{
    /// <summary>Initializes the level.</summary>
    public Level(GameMap map, CameraPose startCamera, int themeIndex, int modelBankIndex, ulong seed)
    {
        Map = map;
        StartCamera = startCamera;
        ThemeIndex = themeIndex;
        ModelBankIndex = modelBankIndex;
        Seed = seed;
    }

    /// <summary>Gets the map.</summary>
    public GameMap Map { get; }

    /// <summary>Gets the initial camera.</summary>
    public CameraPose StartCamera { get; }

    /// <summary>Gets the index of the terrain theme.</summary>
    public int ThemeIndex { get; }

    /// <summary>Gets the index of the model bank.</summary>
    public int ModelBankIndex { get; }

    /// <summary>Gets the seed of the simulation.</summary>
    public ulong Seed { get; }
}
