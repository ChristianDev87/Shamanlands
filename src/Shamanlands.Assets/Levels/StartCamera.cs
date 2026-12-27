namespace Shamanlands.Assets.Levels;

/// <summary>Initial camera of an original level.</summary>
public sealed class StartCamera
{
    /// <summary>Initializes the start camera.</summary>
    public StartCamera(int x, int y, int heading)
    {
        X = x;
        Y = y;
        Heading = heading;
    }

    /// <summary>Gets the X position of the camera target in <see cref="LevelMap.PositionUnitsPerCell"/>.</summary>
    public int X { get; }

    /// <summary>Gets the Y position of the camera target in <see cref="LevelMap.PositionUnitsPerCell"/>.</summary>
    public int Y { get; }

    /// <summary>Gets the clockwise angle from north, 2048 units per turn.</summary>
    public int Heading { get; }
}
