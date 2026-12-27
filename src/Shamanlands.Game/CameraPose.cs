namespace Shamanlands.Game;

/// <summary>Position and orientation of the camera.</summary>
public sealed class CameraPose
{
    /// <summary>Initializes the camera pose.</summary>
    public CameraPose(int x, int y, int heading)
    {
        X = x;
        Y = y;
        Heading = heading;
    }

    /// <summary>Gets the X position of the camera target in map units, see <c>Heightmap.UnitsPerCell</c>.</summary>
    public int X { get; }

    /// <summary>Gets the Y position of the camera target in map units, see <c>Heightmap.UnitsPerCell</c>.</summary>
    public int Y { get; }

    /// <summary>Gets the clockwise angle from north, 2048 units per turn.</summary>
    public int Heading { get; }

    /// <summary>Heading units per turn.</summary>
    public const int HeadingUnitsPerTurn = 2048;
}
