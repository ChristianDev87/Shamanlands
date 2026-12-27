using Shamanlands.Core;

namespace Shamanlands.Session;

/// <summary>The camera at the beginning.</summary>
/// <param name="X">Middle of the screen from the left edge of the map, 1024 are one cell.</param>
/// <param name="Y">Middle of the screen from the upper edge of the map, 1024 are one cell.</param>
/// <param name="Direction">Where one looks: 0 is north, then clockwise, 2048 are a whole turn.</param>
public readonly record struct CameraStart(int X, int Y, int Direction)
{
    // Where no direction is given the original looks to the north-east, measured on mission 2
    private const int UsualDirection = 256;

    /// <summary>Shows the start of the first tribe.</summary>
    public static CameraStart AtFirstTribe(MapLayout map)
    {
        Cell start = map.Starts.Count > 0 ? map.Starts[0] : default;
        return new CameraStart(
            start.X * Terrain.CellSize + Terrain.CellSize / 2,
            start.Y * Terrain.CellSize + Terrain.CellSize / 2,
            UsualDirection);
    }
}
