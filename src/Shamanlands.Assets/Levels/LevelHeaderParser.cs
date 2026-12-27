using System.Buffers.Binary;
using Shamanlands.Assets.Themes;

namespace Shamanlands.Assets.Levels;

/// <summary>Parses level header files (levels/levl2NNN.hdr).</summary>
public static class LevelHeaderParser
{
    private const int FileSize = 616;
    private const int ThemeOffset = 96;
    private const int ModelBankOffset = 97;
    private const int CameraXOffset = 612;
    private const int CameraYOffset = 613;
    private const int CameraHeadingOffset = 614;

    // The camera position is stored in half cells
    private const int UnitsPerHalfCell = LevelMap.PositionUnitsPerCell / 2;
    private const int MapWidth = LevelMap.Size * LevelMap.PositionUnitsPerCell;

    /// <summary>Parses a level header file.</summary>
    /// <exception cref="AssetException">The file is invalid.</exception>
    public static LevelHeader Parse(AssetFile file)
    {
        if (file.Data.Length < FileSize)
        {
            throw new AssetException(file.Name, "The file is too short.");
        }

        int themeIndex = file.Data[ThemeOffset];
        if (themeIndex >= TerrainTheme.Count)
        {
            throw new AssetException(file.Name, $"Unknown terrain theme {themeIndex}.");
        }

        return new LevelHeader(themeIndex, file.Data[ModelBankOffset], ParseCamera(file.Data));
    }

    private static StartCamera? ParseCamera(ReadOnlySpan<byte> data)
    {
        if (BinaryPrimitives.ReadInt32LittleEndian(data[CameraXOffset..]) == 0)
        {
            return null;
        }

        int x = data[CameraXOffset] * UnitsPerHalfCell;
        int y = (MapWidth - data[CameraYOffset] * UnitsPerHalfCell) % MapWidth;
        int heading = BinaryPrimitives.ReadUInt16LittleEndian(data[CameraHeadingOffset..]);
        return new StartCamera(x, y, heading);
    }
}
