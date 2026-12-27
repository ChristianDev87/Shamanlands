namespace Shamanlands.Assets.Themes;

/// <summary>Loads terrain themes from the original game.</summary>
public sealed class TerrainThemeLoader
{
    // Each theme is identified by one character in its file names
    private const string ThemeIds = "0123456789abcdefghijklmnopqrstuvwxyz";

    private readonly GameInstallation _installation;

    /// <summary>Initializes the loader.</summary>
    public TerrainThemeLoader(GameInstallation installation)
    {
        _installation = installation;
    }

    /// <summary>Loads a theme by its zero-based index.</summary>
    /// <exception cref="AssetException">A file is missing or invalid.</exception>
    public TerrainTheme Load(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, TerrainTheme.Count);

        char id = ThemeIds[index];
        Palette palette = new Palette(_installation.ReadFile($"data/pal0-{id}.dat"));
        byte[] colorIndices = ReadImage($"data/bigf0-{id}.dat", TerrainTheme.ShadeCount, TerrainTheme.HeightCount);
        byte[] cliffIndices = ReadImage(
            $"data/cliff0-{id}.dat", TerrainTheme.CliffColorCount, TerrainTheme.SlopeCount);
        return new TerrainTheme(
            colorIndices,
            colors: palette.ConvertToRgb(colorIndices),
            cliffColors: palette.ConvertToRgb(cliffIndices),
            detailTexture: ReadDetailTexture($"data/disp0-{id}.dat"),
            waveTexture: ReadImage("data/watdisp.dat", TerrainTheme.TextureSize, TerrainTheme.TextureSize),
            sky: LoadSky(id));
    }

    private byte[] ReadImage(string fileName, int width, int height)
    {
        AssetFile file = _installation.ReadFile(fileName);
        if (file.Data.Length != width * height)
        {
            throw new AssetException(file.Name, $"Expected an image of {width} x {height} pixels.");
        }

        return file.Data;
    }

    private byte[] ReadDetailTexture(string fileName)
    {
        // The file stores signed bytes
        byte[] pixels = ReadImage(fileName, TerrainTheme.TextureSize, TerrainTheme.TextureSize);
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = (byte)(pixels[i] ^ 0x80);
        }

        return pixels;
    }

    private SkyTextures? LoadSky(char id)
    {
        string gradient = $"data/d3d/DSky0-{id}b.PNG";
        string lowerClouds = $"data/d3d/DSky0-{id}1.PNG";
        string upperClouds = $"data/d3d/DSky0-{id}2.PNG";
        if (!_installation.FileExists(gradient) ||
            !_installation.FileExists(lowerClouds) ||
            !_installation.FileExists(upperClouds))
        {
            return null;
        }

        return new SkyTextures(
            _installation.ReadFile(gradient).Data,
            _installation.ReadFile(lowerClouds).Data,
            _installation.ReadFile(upperClouds).Data);
    }
}
