namespace Shamanlands.Core;

/// <summary>Waves of a single length: a height by chance at every node, softly blended in between.</summary>
internal sealed class WaveLayer
{
    private const long One = 1024;

    private readonly int _mapSize;
    private readonly Grid _nodes;
    private readonly int _spacing;
    private readonly long[] _heights;

    /// <summary>With so many nodes side by side on the map.</summary>
    public WaveLayer(int mapSize, int count, RandomSequence random)
    {
        _mapSize = mapSize;
        _nodes = new Grid(count);
        _spacing = mapSize / count;
        _heights = new long[_nodes.CellCount];
        for (int i = 0; i < _heights.Length; i++)
        {
            _heights[i] = random.Below(2 * (int)One + 1) - One;
        }
    }

    /// <summary>Adds these waves to the heights of a whole map, the largest as high as given.</summary>
    public void AddTo(int[] sum, long largest)
    {
        for (int y = 0; y < _mapSize; y++)
        {
            for (int x = 0; x < _mapSize; x++)
            {
                sum[y * _mapSize + x] += (int)(HeightAt(x, y) * largest / One);
            }
        }
    }

    // From -One to One
    private long HeightAt(int x, int y)
    {
        var node = new Cell(x / _spacing, y / _spacing);
        long right = Soften(x % _spacing);
        long down = Soften(y % _spacing);
        long above = NodeHeight(node) * (One - right) + NodeHeight(node + new Cell(1, 0)) * right;
        long below = NodeHeight(node + new Cell(0, 1)) * (One - right) + NodeHeight(node + new Cell(1, 1)) * right;
        return (above * (One - down) + below * down) / (One * One);
    }

    private long NodeHeight(Cell node) => _heights[_nodes.Index(node)];

    // Goes softly from 0 to One on the way from one node to the next
    private long Soften(int step)
    {
        long t = step * One / _spacing;
        return t * t * (3 * One - 2 * t) / (One * One);
    }
}
