using System.Buffers.Binary;

namespace Shamanlands.Original;

/// <summary>What one sees first in a mission, from a file like levels/levl2001.hdr.</summary>
/// <param name="X">Middle of the screen from the left edge of the map, 512 are one cell.</param>
/// <param name="Y">Middle of the screen from the upper edge of the map, 512 are one cell.</param>
/// <param name="Direction">Where one looks: 0 is north, then clockwise, 2048 are a whole turn.</param>
public readonly record struct StartView(int X, int Y, int Direction)
{
    // The last four bytes of the file. Found because the running original shows the same spot at the beginning
    private const int FileLength = 616;
    private const int PlaceX = 612;
    private const int PlaceY = 613;
    private const int PlaceDirection = 614;

    // The spot is counted in half cells
    private const int StepsPerHalfCell = 256;
    private const int MapWidth = 65536;

    /// <summary>
    /// Understands the content of such a file. Many missions note nothing, they begin with the shaman.
    /// </summary>
    /// <exception cref="OriginalFileException">The file is too short.</exception>
    public static StartView? Read(ReadOnlySpan<byte> file)
    {
        if (file.Length < FileLength)
        {
            throw new OriginalFileException("Der Kartenkopf des Originals ist zu kurz");
        }

        if (BinaryPrimitives.ReadInt32LittleEndian(file[PlaceX..]) == 0)
        {
            return null;
        }

        return new StartView(
            X: file[PlaceX] * StepsPerHalfCell,
            Y: (MapWidth - file[PlaceY] * StepsPerHalfCell) % MapWidth,
            Direction: BinaryPrimitives.ReadUInt16LittleEndian(file[PlaceDirection..]));
    }
}
