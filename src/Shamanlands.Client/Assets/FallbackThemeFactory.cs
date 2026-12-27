using Godot;
using Shamanlands.Assets.Themes;

namespace Shamanlands.Client.Assets;

/// <summary>Creates a simple terrain theme that is used when the original game is not installed.</summary>
internal static class FallbackThemeFactory
{
    private const int BytesPerPixel = 3;

    // The color index combines 16 height levels with 8 shades
    private const int ShadesPerLevel = 8;

    private static readonly Color[] SeaColors =
    {
        new Color(0.12f, 0.28f, 0.45f), new Color(0.20f, 0.40f, 0.58f),
    };

    private static readonly Color[] LandColors =
    {
        new Color(0.72f, 0.64f, 0.42f), new Color(0.35f, 0.50f, 0.20f), new Color(0.50f, 0.45f, 0.33f),
        new Color(0.62f, 0.58f, 0.52f),
    };

    /// <summary>Creates the theme.</summary>
    public static TerrainTheme Create()
    {
        return new TerrainTheme(
        CreateColorIndices(),
        CreateSeaColors(),
        CreateCliffColors(),
        CreateNoise(frequency: 0.05f),
        CreateNoise(frequency: 0.02f),
        sky: null);
    }

    private static byte[] CreateColorIndices()
    {
        byte[] indices = new byte[TerrainTheme.ShadeCount * TerrainTheme.HeightCount];
        for (int i = 0; i < indices.Length; i++)
        {
            int shade = i % TerrainTheme.ShadeCount;
            int height = Math.Max(i / TerrainTheme.ShadeCount - TerrainTheme.SeaLevelRow, 0);
            int levelCount = TerrainTheme.CliffColorCount / ShadesPerLevel;
            int level = height * levelCount / (TerrainTheme.HeightCount - TerrainTheme.SeaLevelRow);
            indices[i] = (byte)(level * ShadesPerLevel + shade * ShadesPerLevel / TerrainTheme.ShadeCount);
        }

        return indices;
    }

    private static byte[] CreateSeaColors()
    {
        using Gradient gradient = CreateGradient(SeaColors);
        byte[] pixels = new byte[TerrainTheme.ShadeCount * TerrainTheme.HeightCount * BytesPerPixel];
        for (int i = 0; i < pixels.Length / BytesPerPixel; i++)
        {
            float shade = (float)(i % TerrainTheme.ShadeCount) / TerrainTheme.ShadeCount;
            float depth = (float)(i / TerrainTheme.ShadeCount) / TerrainTheme.SeaLevelRow;
            SetPixel(pixels, i, gradient.Sample(depth) * (1.5f - shade));
        }

        return pixels;
    }

    private static byte[] CreateCliffColors()
    {
        using Gradient gradient = CreateGradient(LandColors);
        byte[] pixels = new byte[TerrainTheme.CliffColorCount * TerrainTheme.SlopeCount * BytesPerPixel];
        for (int i = 0; i < pixels.Length / BytesPerPixel; i++)
        {
            int index = i % TerrainTheme.CliffColorCount;
            int shade = index % ShadesPerLevel;
            float height = (float)(index - shade) / TerrainTheme.CliffColorCount;
            SetPixel(pixels, i, gradient.Sample(height) * (1.4f - 0.8f * shade / ShadesPerLevel));
        }

        return pixels;
    }

    private static byte[] CreateNoise(float frequency)
    {
        using FastNoiseLite noise = new FastNoiseLite { Frequency = frequency };
        using Image image = noise.GetSeamlessImage(TerrainTheme.TextureSize, TerrainTheme.TextureSize);
        return image.GetData();
    }

    private static Gradient CreateGradient(Color[] colors)
    {
        float[] offsets = new float[colors.Length];
        for (int i = 0; i < offsets.Length; i++)
        {
            offsets[i] = (float)i / (offsets.Length - 1);
        }

        return new Gradient { Colors = colors, Offsets = offsets };
    }

    private static void SetPixel(byte[] pixels, int index, Color color)
    {
        pixels[index * BytesPerPixel] = (byte)color.R8;
        pixels[index * BytesPerPixel + 1] = (byte)color.G8;
        pixels[index * BytesPerPixel + 2] = (byte)color.B8;
    }
}
