namespace Shamanlands.Assets.Models;

/// <summary>Loads model banks from the original game.</summary>
public sealed class ModelBankLoader
{
    private readonly GameInstallation _installation;

    /// <summary>Initializes the loader.</summary>
    public ModelBankLoader(GameInstallation installation)
    {
        _installation = installation;
    }

    /// <summary>Loads a model bank by its index.</summary>
    /// <exception cref="AssetException">A file is missing.</exception>
    public ModelBank Load(int index)
    {
        return new ModelBank(
            _installation.ReadFile($"objects/objs0-{index}.dat"),
            _installation.ReadFile($"objects/facs0-{index}.dat"),
            _installation.ReadFile($"objects/pnts0-{index}.dat"));
    }
}
