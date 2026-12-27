using System.Buffers.Binary;

namespace Shamanlands.Original;

/// <summary>The map of a mission of the original, a file like levels/levl2001.dat.</summary>
/// <param name="Heights">
/// Height of every corner, row by row. 256 are as high as a cell is wide.
/// </param>
/// <param name="Shamans">In the order of the tribes, that of the player comes first.</param>
public sealed record MissionMap(IReadOnlyList<int> Heights, IReadOnlyList<Shaman> Shamans)
{
    /// <summary>Cells per side.</summary>
    public const int Size = 128;

    // The things on the map: 2000 entries, of which only the beginning is known
    private const int FirstThing = 81987;
    private const int ThingLength = 55;
    private const int ThingCount = 2000;
    private const byte PersonClass = 1;
    private const byte ShamanKind = 7;

    private const int MapWidth = Size * Shaman.StepsPerCell;

    /// <summary>Understands the content of such a file.</summary>
    /// <exception cref="OriginalFileException">The file is too short.</exception>
    public static MissionMap Read(ReadOnlySpan<byte> file)
    {
        if (file.Length < FirstThing + ThingLength * ThingCount)
        {
            throw new OriginalFileException("Die Karte des Originals ist zu kurz");
        }

        return new MissionMap(ReadHeights(file), ReadShamans(file));
    }

    private static int[] ReadHeights(ReadOnlySpan<byte> file)
    {
        int[] heights = new int[Size * Size];
        for (int row = 0; row < Size; row++)
        {
            // The original counts rows from the front to the back. Read as they are, the world would be mirrored
            int line = (Size - row) % Size;
            for (int column = 0; column < Size; column++)
            {
                int place = (line * Size + column) * sizeof(ushort);
                heights[row * Size + column] = BinaryPrimitives.ReadUInt16LittleEndian(file[place..]);
            }
        }

        return heights;
    }

    private static Shaman[] ReadShamans(ReadOnlySpan<byte> file)
    {
        var shamans = new List<Shaman>();
        for (int i = 0; i < ThingCount; i++)
        {
            ReadOnlySpan<byte> thing = file.Slice(FirstThing + i * ThingLength, ThingLength);
            if (thing[0] == ShamanKind && thing[1] == PersonClass)
            {
                int x = BinaryPrimitives.ReadUInt16LittleEndian(thing[3..]);
                int y = BinaryPrimitives.ReadUInt16LittleEndian(thing[5..]);
                shamans.Add(new Shaman(Tribe: thing[2], X: x, Y: (MapWidth - y) % MapWidth));
            }
        }

        return [.. shamans.OrderBy(shaman => shaman.Tribe)];
    }
}
