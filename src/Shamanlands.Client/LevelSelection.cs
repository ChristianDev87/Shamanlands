using Godot;
using Shamanlands.Assets;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Game;

namespace Shamanlands.Client;

/// <summary>Selects the level to play by keyboard. Will be replaced by a menu.</summary>
internal sealed class LevelSelection
{
    private const int MinTribeCount = 2;

    private MapGeneratorSettings _generatorSettings = new MapGeneratorSettings(size: 256, tribeCount: 4, seed: 1, MapType.Hills);
    private int _campaignLevel = 1;
    private bool _isCampaignSelected = true;

    /// <summary>Gets or sets whether the levels of the original campaign can be selected.</summary>
    public bool IsCampaignAvailable { get; set; }

    /// <summary>Gets the display name of the selected level.</summary>
    public string Title
    {
        get
        {
            if (UseCampaign)
            {
                return $"Original, Karte {_campaignLevel}";
            }

            string type = GetMapTypeName(_generatorSettings.Type);
            int size = _generatorSettings.Size;
            int tribeCount = _generatorSettings.TribeCount;
            return $"{type} Nr. {_generatorSettings.Seed}, {size} x {size} Felder, {tribeCount} Stämme";
        }
    }

    private bool UseCampaign
    {
        get
        {
            return _isCampaignSelected && IsCampaignAvailable;
        }
    }

    /// <summary>Creates the selected level.</summary>
    /// <exception cref="AssetException">A file of the original game is missing or invalid.</exception>
    public Level CreateLevel(GameInstallation? installation)
    {
        if (UseCampaign && installation is not null)
        {
            return LevelFactory.LoadCampaignLevel(installation, _campaignLevel);
        }

        return LevelFactory.Generate(_generatorSettings);
    }

    /// <summary>Handles a key press. Returns whether the selection has changed.</summary>
    public bool HandleKey(Key key)
    {
        if (key == Key.M && IsCampaignAvailable)
        {
            _isCampaignSelected = true;
            return true;
        }

        if (UseCampaign && (key == Key.N || key == Key.B))
        {
            ChangeCampaignLevel(key);
            return true;
        }

        return ChangeGeneratorSettings(key);
    }

    private void ChangeCampaignLevel(Key key)
    {
        if (key == Key.N)
        {
            _campaignLevel++;
        }
        else
        {
            _campaignLevel--;
        }

        if (_campaignLevel > LevelFactory.CampaignLevelCount)
        {
            _campaignLevel = 1;
        }
        else if (_campaignLevel < 1)
        {
            _campaignLevel = LevelFactory.CampaignLevelCount;
        }
    }

    private bool ChangeGeneratorSettings(Key key)
    {
        int size = _generatorSettings.Size;
        int tribeCount = _generatorSettings.TribeCount;
        ulong seed = _generatorSettings.Seed;
        MapType type = _generatorSettings.Type;
        switch (key)
        {
            case Key.Key1:
                type = MapType.Hills;
                break;
            case Key.Key2:
                type = MapType.Islands;
                break;
            case Key.Key3:
                type = MapType.Mountains;
                break;
            case Key.Key4:
                type = MapType.Lakes;
                break;
            case Key.Key5:
                type = MapType.InlandSea;
                break;
            case Key.N:
                seed++;
                break;
            case Key.B:
                seed = Math.Max(seed - 1, 1);
                break;
            case Key.G:
                size = GetNextSize(size);
                break;
            case Key.T:
                tribeCount = GetNextTribeCount(tribeCount);
                break;
            default:
                return false;
        }

        _generatorSettings = new MapGeneratorSettings(size, tribeCount, seed, type);
        _isCampaignSelected = false;
        return true;
    }

    private static int GetNextSize(int size)
    {
        if (size == MapGenerator.MaxSize)
        {
            return MapGenerator.MinSize;
        }

        return size * 2;
    }

    private static int GetNextTribeCount(int tribeCount)
    {
        if (tribeCount == MapGenerator.MaxTribeCount)
        {
            return MinTribeCount;
        }

        return tribeCount + 1;
    }

    private static string GetMapTypeName(MapType type)
    {
        switch (type)
        {
            case MapType.Hills:
                return "Hügelland";
            case MapType.Islands:
                return "Inseln";
            case MapType.Mountains:
                return "Gebirge";
            case MapType.Lakes:
                return "Seenland";
            case MapType.InlandSea:
                return "Ringmeer";
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown map type.");
        }
    }
}
