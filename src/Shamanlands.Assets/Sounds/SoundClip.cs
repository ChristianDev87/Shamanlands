namespace Shamanlands.Assets.Sounds;

/// <summary>A recording with 16 bits per sample.</summary>
public sealed class SoundClip
{
    /// <summary>Initializes the recording.</summary>
    public SoundClip(int sampleRate, bool isStereo, byte[] samples)
    {
        SampleRate = sampleRate;
        IsStereo = isStereo;
        Samples = samples;
    }

    /// <summary>Gets the samples per second.</summary>
    public int SampleRate { get; }

    /// <summary>Gets whether the samples of the left and right channel alternate.</summary>
    public bool IsStereo { get; }

    /// <summary>Gets the samples as little-endian numbers.</summary>
    public byte[] Samples { get; }
}
