using Shamanlands.Core.Common;

namespace Shamanlands.Core.MapGeneration;

/// <summary>
/// Fractal value noise: several octaves of noise, each with twice the frequency of the previous one.
/// </summary>
internal sealed class FractalNoise
{
    private readonly int _frequency;
    private readonly long _amplitude;
    private readonly long _persistencePercent;

    /// <summary>Initializes the noise parameters.</summary>
    /// <param name="frequency">Noise cells per map side in the first octave.</param>
    /// <param name="amplitude">Amplitude of the first octave.</param>
    /// <param name="persistencePercent">Amplitude of each octave relative to the previous one.</param>
    public FractalNoise(int frequency, long amplitude, long persistencePercent)
    {
        _frequency = frequency;
        _amplitude = amplitude;
        _persistencePercent = persistencePercent;
    }

    /// <summary>Returns one row-major noise value per cell. The result tiles seamlessly.</summary>
    public int[] Generate(int mapSize, DeterministicRandom random)
    {
        int[] result = new int[mapSize * mapSize];
        long amplitude = _amplitude;
        for (int frequency = _frequency; frequency <= mapSize / 4; frequency *= 2)
        {
            ValueNoiseLayer layer = new ValueNoiseLayer(mapSize, frequency, random);
            layer.AddTo(result, amplitude);
            amplitude = amplitude * _persistencePercent / 100;
        }

        return result;
    }
}
