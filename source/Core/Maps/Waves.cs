namespace Shamanlands.Core;

/// <summary>
/// Hills and valleys of several sizes on top of each other. This describes the largest, every finer one is half as
/// long.
/// </summary>
/// <param name="Count">How many of the largest fit side by side on the map.</param>
/// <param name="Height">Height of the largest.</param>
/// <param name="KeptPercent">How much of the height is left with every finer one.</param>
internal readonly record struct Waves(int Count, long Height, long KeptPercent)
{
    /// <summary>
    /// Hills and valleys by chance, one height per corner. They fit together at the edge of the map.
    /// </summary>
    public int[] Create(int mapSize, RandomSequence random)
    {
        int[] sum = new int[mapSize * mapSize];
        long height = Height;
        for (int count = Count; count <= mapSize / 4; count *= 2)
        {
            new WaveLayer(mapSize, count, random).AddTo(sum, height);
            height = height * KeptPercent / 100;
        }

        return sum;
    }
}
