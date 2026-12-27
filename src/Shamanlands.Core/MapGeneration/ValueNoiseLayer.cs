using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Single octave of value noise with smoothstep interpolation, in fixed-point arithmetic.</summary>
internal sealed class ValueNoiseLayer
{
    private const int One = 1024;

    private readonly int _mapSize;
    private readonly int _spacing;
    private readonly Grid _lattice;
    private readonly long[] _values;

    /// <summary>Initializes the lattice with <paramref name="frequency"/> random values per map side.</summary>
    public ValueNoiseLayer(int mapSize, int frequency, DeterministicRandom random)
    {
        _mapSize = mapSize;
        _spacing = mapSize / frequency;
        _lattice = new Grid(frequency);
        _values = new long[_lattice.CellCount];
        for (int i = 0; i < _values.Length; i++)
        {
            _values[i] = random.Next(2 * One + 1) - One;
        }
    }

    /// <summary>Adds the noise, scaled by <paramref name="amplitude"/>, to row-major map values.</summary>
    public void AddTo(int[] target, long amplitude)
    {
        for (int y = 0; y < _mapSize; y++)
        {
            for (int x = 0; x < _mapSize; x++)
            {
                target[y * _mapSize + x] += (int)(Sample(x, y) * amplitude / One);
            }
        }
    }

    private long Sample(int x, int y)
    {
        Cell node = new Cell(x / _spacing, y / _spacing);
        long tx = SmoothStep(x % _spacing);
        long ty = SmoothStep(y % _spacing);
        long top = GetValue(node) * (One - tx) + GetValue(node + new Cell(1, 0)) * tx;
        long bottom = GetValue(node + new Cell(0, 1)) * (One - tx) + GetValue(node + new Cell(1, 1)) * tx;
        return (top * (One - ty) + bottom * ty) / (One * One);
    }

    private long GetValue(Cell node)
    {
        return _values[_lattice.GetIndex(node)];
    }

    private long SmoothStep(int offset)
    {
        long t = offset * One / _spacing;
        return t * t * (3 * One - 2 * t) / (One * One);
    }
}
