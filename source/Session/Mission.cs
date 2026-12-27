using Shamanlands.Core;
using Shamanlands.Original;

namespace Shamanlands.Session;

/// <summary>Everything a mission begins with.</summary>
public sealed record Mission(MapLayout Map, CameraStart Camera)
{
    /// <summary>The campaign of the original has so many missions.</summary>
    public const int Count = 25;

    // Theirs is 256 for the width of a cell
    private const int HeightFactor = Terrain.CellSize / 256;
    private const int StepLength = Terrain.CellSize / Shaman.StepsPerCell;

    /// <summary>Loads a mission of the original, counted from 1.</summary>
    /// <exception cref="OriginalFileException">A file is missing or broken.</exception>
    public static Mission Load(Installation installation, int number)
    {
        string name = $"levels/levl2{number:D3}";
        MapLayout map = LayoutOf(MissionMap.Read(installation.Read(name + ".dat")));
        CameraStart camera = StartView.Read(installation.Read(name + ".hdr")) is { } view
            ? new CameraStart(view.X * StepLength, view.Y * StepLength, view.Direction)
            : CameraStart.AtFirstTribe(map);
        return new Mission(map, camera);
    }

    /// <summary>Turns a map of the original into one for this game.</summary>
    public static MapLayout LayoutOf(MissionMap map)
    {
        int[] heights = [.. map.Heights.Select(height => height * HeightFactor)];
        IEnumerable<Cell> starts = map.Shamans.Select(shaman =>
            new Cell(shaman.X / Shaman.StepsPerCell, shaman.Y / Shaman.StepsPerCell));
        return new MapLayout(new Terrain(new Grid(MissionMap.Size), heights), [.. starts]);
    }
}
