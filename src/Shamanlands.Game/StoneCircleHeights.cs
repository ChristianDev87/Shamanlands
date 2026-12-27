using Shamanlands.Core.Terrain;

namespace Shamanlands.Game;

/// <summary>
/// Heights of the stone circles in the original campaign. They are not part of the level files and follow no simple
/// rule, so each of them was measured in the running original. Tribes that are not listed have no circle.
/// </summary>
public static class StoneCircleHeights
{
    // Heights on random maps are rounded to this step
    private const int HeightStep = 256;

    // One row per level, starting with level 1. The columns are the tribes, 0 means that there is no circle
    private static readonly int[,] Heights =
    {
        { 128, 0, 0, 0 },
        { 128, 0, 0, 0 },
        { 128, 0, 192, 0 },
        { 64, 0, 0, 128 },
        { 64, 256, 0, 0 },
        { 192, 0, 128, 128 },
        { 128, 0, 128, 0 },
        { 128, 64, 0, 0 },
        { 128, 0, 128, 0 },
        { 0, 0, 0, 0 },
        { 128, 0, 128, 192 },
        { 512, 1024, 320, 640 },
        { 896, 0, 64, 192 },
        { 192, 128, 512, 960 },
        { 0, 0, 0, 0 },
        { 192, 128, 256, 128 },
        { 512, 640, 512, 576 },
        { 192, 64, 128, 448 },
        { 1024, 64, 832, 0 },
        { 448, 576, 0, 0 },
        { 1024, 64, 0, 0 },
        { 0, 64, 64, 1024 },
        { 320, 64, 512, 64 },
        { 192, 576, 192, 640 },
        { 0, 576, 576, 576 },
    };

    /// <summary>Returns the height for a circle on a map that does not define one.</summary>
    public static int ChooseHeight(Heightmap heightmap, Cell center)
    {
        int sum = heightmap.GetHeight(center) + heightmap.GetHeight(center + new Cell(1, 0)) +
            heightmap.GetHeight(center + new Cell(0, 1)) + heightmap.GetHeight(center + new Cell(1, 1));
        int height = (sum / 4 + HeightStep / 2) / HeightStep * HeightStep;
        return Math.Max(height, HeightStep);
    }

    /// <summary>Returns the height in height units of the original, or 0 if there is no circle.</summary>
    public static int GetHeight(int levelNumber, int tribe)
    {
        return Heights[levelNumber - 1, tribe];
    }
}
