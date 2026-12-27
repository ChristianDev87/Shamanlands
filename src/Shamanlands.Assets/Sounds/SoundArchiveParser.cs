using System.Buffers.Binary;

namespace Shamanlands.Assets.Sounds;

/// <summary>Reads single recordings from a sound archive (SDT). The archives are too large to load them completely.</summary>
public static class SoundArchiveParser
{
    private const int OffsetSize = 4;
    private const int HeaderSize = 40;

    // Offsets within the header of a recording
    private const int HeaderSizeOffset = 0;
    private const int DataSizeOffset = 4;
    private const int SampleRateOffset = 24;
    private const int BitsPerSampleOffset = 26;
    private const int FormatOffset = 27;

    private const int SupportedBitsPerSample = 16;
    private const int PcmFormat = 2;
    private const int StereoFlag = 1;
    private const int MaxDataSize = 1 << 26;

    /// <summary>Reads a recording by its zero-based index.</summary>
    /// <param name="stream">The archive.</param>
    /// <param name="name">Name of the archive for error messages.</param>
    /// <param name="index">Index of the recording.</param>
    /// <exception cref="AssetException">The archive is invalid or does not contain the recording.</exception>
    public static SoundClip Parse(Stream stream, string name, int index)
    {
        int count = BinaryPrimitives.ReadInt32LittleEndian(Read(stream, name, 0, OffsetSize));
        if (index < 0 || index >= count)
        {
            throw new AssetException(name, $"Sound {index} does not exist.");
        }

        long start = BinaryPrimitives.ReadUInt32LittleEndian(Read(stream, name, (index + 1L) * OffsetSize, OffsetSize));
        byte[] header = Read(stream, name, start, HeaderSize);
        uint headerSize = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(HeaderSizeOffset));
        uint dataSize = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(DataSizeOffset));
        int format = header[FormatOffset];
        bool isSupported = header[BitsPerSampleOffset] == SupportedBitsPerSample && (format & ~StereoFlag) == PcmFormat;
        if (!isSupported || dataSize > MaxDataSize)
        {
            throw new AssetException(name, $"The format of sound {index} is not supported.");
        }

        return new SoundClip(
            BinaryPrimitives.ReadUInt16LittleEndian(header.AsSpan(SampleRateOffset)),
            isStereo: (format & StereoFlag) != 0,
            Read(stream, name, start + headerSize, (int)dataSize));
    }

    private static byte[] Read(Stream stream, string name, long position, int size)
    {
        byte[] data = new byte[size];
        stream.Position = position;
        if (stream.ReadAtLeast(data, size, throwOnEndOfStream: false) < size)
        {
            throw new AssetException(name, "The file is too short.");
        }

        return data;
    }
}
