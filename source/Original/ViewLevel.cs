using System.Buffers.Binary;

namespace Shamanlands.Original;

/// <summary>
/// One of the three steps in which the original goes closer or further away. After the last one it shows the whole
/// world as a globe.
/// </summary>
/// <param name="Tilt">Downwards from the horizon, 2048 are a whole turn.</param>
/// <param name="FocalLength">In 32nds of a screen line, on a screen with 480 lines.</param>
/// <param name="Bend">
/// How strongly the world is bent, 0 is flat. The ground sinks by distance * distance * bend / 4194304 cells.
/// </param>
/// <param name="Distance">From the eye to the point it looks at, 256 are one cell.</param>
/// <param name="ShiftDown">So many screen lines the point lies below the middle of the screen.</param>
public readonly record struct ViewLevel(int Tilt, int FocalLength, int Bend, int Distance, int ShiftDown)
{
    private const int WholeTurn = 2048;

    // Found by comparing the numbers in the file with what one sees. It holds five blocks for every screen size, the
    // first ones are for 640 x 480
    private const int BlockLength = 94;
    private const int BlockCount = 5;

    private const int PlaceBend = 0;
    private const int PlaceFocalLength = 8;
    private const int PlaceDistance = 16;
    private const int PlaceTilt = 32;
    private const int PlaceShiftDown = 44;

    // From close by to far away
    private static readonly int[] Blocks = [3, 0, 2];

    /// <summary>
    /// Understands the content of data/VCONFIG0.DAT. The steps go from close by to far away.
    /// </summary>
    /// <exception cref="OriginalFileException">The file is too short.</exception>
    public static IReadOnlyList<ViewLevel> ReadAll(ReadOnlySpan<byte> file)
    {
        if (file.Length < BlockCount * BlockLength)
        {
            throw new OriginalFileException("Die Kameradatei des Originals ist zu kurz");
        }

        var levels = new List<ViewLevel>();
        foreach (int block in Blocks)
        {
            levels.Add(ReadBlock(file.Slice(block * BlockLength, BlockLength)));
        }

        return levels;
    }

    private static ViewLevel ReadBlock(ReadOnlySpan<byte> block) => new(
        // The file turns the other way round
        Tilt: (WholeTurn - BinaryPrimitives.ReadInt32LittleEndian(block[PlaceTilt..])) % WholeTurn,
        FocalLength: BinaryPrimitives.ReadInt32LittleEndian(block[PlaceFocalLength..]),
        Bend: BinaryPrimitives.ReadInt32LittleEndian(block[PlaceBend..]),
        Distance: BinaryPrimitives.ReadInt32LittleEndian(block[PlaceDistance..]),
        ShiftDown: BinaryPrimitives.ReadInt16LittleEndian(block[PlaceShiftDown..]));
}
