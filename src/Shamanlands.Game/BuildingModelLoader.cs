using Shamanlands.Assets;
using Shamanlands.Assets.Models;
using Shamanlands.Core.Buildings;

namespace Shamanlands.Game;

/// <summary>Loads the models of buildings from the model bank of a level.</summary>
public sealed class BuildingModelLoader
{
    // Model indices in a regular model bank. Each tribe has its own models
    private const int FirstTower = 79;
    private const int FirstBoatHut = 83;
    private const int FirstAirshipHut = 87;
    private const int FirstSpyHut = 91;
    private const int FirstTemple = 95;
    private const int FirstFirewarriorHut = 99;
    private const int FirstWarriorHut = 103;
    private const int FirstHut = 107;
    private const int HutModelsPerStyle = 12;
    private const int Vault = 152;
    private const int ClosedVaultPose = 154;
    private const int Prison = 156;
    private const int RegularModelCount = 158;

    // Bank 0 contains additional models before the buildings, but not the prison
    private const int DefaultBankIndex = 0;
    private const int DefaultBankModelCount = 194;
    private const int DefaultBankOffset = 38;
    private const int CompleteBankIndex = 2;

    private readonly ModelBankLoader _loader;
    private readonly ModelBank _bank;
    private readonly int _indexOffset;

    /// <summary>Initializes the loader.</summary>
    /// <exception cref="AssetException">A file is missing.</exception>
    public BuildingModelLoader(GameInstallation installation, int modelBankIndex)
    {
        _loader = new ModelBankLoader(installation);
        _bank = _loader.Load(modelBankIndex);
        if (ModelParser.GetModelCount(_bank) != RegularModelCount)
        {
            // The other banks contain no buildings
            if (ModelParser.GetModelCount(_bank) != DefaultBankModelCount)
            {
                _bank = _loader.Load(DefaultBankIndex);
            }

            _indexOffset = DefaultBankOffset;
        }
    }

    /// <summary>Returns the index of a building model in a regular model bank.</summary>
    public static int GetModelIndex(Building building)
    {
        int tribe = Math.Max(building.Tribe, 0);
        switch (building.Type)
        {
            case BuildingType.GuardTower:
                return FirstTower + tribe;
            case BuildingType.BoatHut:
                return FirstBoatHut + tribe;
            case BuildingType.AirshipHut:
                return FirstAirshipHut + tribe;
            case BuildingType.SpyHut:
                return FirstSpyHut + tribe;
            case BuildingType.Temple:
                return FirstTemple + tribe;
            case BuildingType.FirewarriorHut:
                return FirstFirewarriorHut + tribe;
            case BuildingType.WarriorHut:
                return FirstWarriorHut + tribe;
            case BuildingType.Hut:
                return FirstHut + building.Style * HutModelsPerStyle + tribe * Building.HutLevelCount + building.Level;
            case BuildingType.Vault:
                return Vault;
            case BuildingType.Prison:
                return Prison;
            default:
                throw new ArgumentException($"Unknown building type: {building.Type}", nameof(building));
        }
    }

    /// <summary>Loads a model by its index in a regular model bank.</summary>
    /// <exception cref="AssetException">A file is missing or invalid.</exception>
    public Model Load(int index)
    {
        int poseIndex = index;
        if (index == Vault)
        {
            poseIndex = ClosedVaultPose;
        }

        if (index + _indexOffset >= ModelParser.GetModelCount(_bank))
        {
            return ModelParser.Parse(_loader.Load(CompleteBankIndex), index, poseIndex);
        }

        return ModelParser.Parse(_bank, index + _indexOffset, poseIndex + _indexOffset);
    }
}
