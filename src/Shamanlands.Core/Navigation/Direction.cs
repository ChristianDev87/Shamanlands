using Shamanlands.Core.Common;

namespace Shamanlands.Core.Navigation;

/// <summary>A direction with a fixed length, because the simulation only uses integers.</summary>
public sealed class Direction
{
    /// <summary>Length of a direction.</summary>
    public const int Length = 1024;

    // Length divided by the square root of two
    private const int DiagonalPart = 724;

    /// <summary>The direction of somebody who does not move.</summary>
    public static readonly Direction None = new Direction(0, 0);

    private Direction(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Gets the eastward part.</summary>
    public int X { get; }

    /// <summary>Gets the southward part.</summary>
    public int Y { get; }

    /// <summary>Creates the direction of a distance on the map.</summary>
    public static Direction FromOffset(int offsetX, int offsetY)
    {
        long length = IntMath.Sqrt((long)offsetX * offsetX + (long)offsetY * offsetY);
        if (length == 0)
        {
            return None;
        }

        return new Direction((int)(offsetX * (long)Length / length), (int)(offsetY * (long)Length / length));
    }

    /// <summary>Creates the direction to an adjacent cell. Both parts of the step are between -1 and 1.</summary>
    public static Direction FromStep(int stepX, int stepY)
    {
        int part = Length;
        if (stepX != 0 && stepY != 0)
        {
            part = DiagonalPart;
        }

        return new Direction(stepX * part, stepY * part);
    }
}
