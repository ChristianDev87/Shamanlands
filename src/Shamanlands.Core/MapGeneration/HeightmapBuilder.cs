using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Core.MapGeneration;

/// <summary>Mutable heightmap with the editing operations of the map generators.</summary>
internal sealed class HeightmapBuilder
{
    private const int One = 1024;
    private const int BuildingHeight = 1500;

    private const int PathSegments = 4;
    private const int PathStepLength = 3;

    // Sideways offset of path points, in thousandths of the path length
    private const int MaxPathOffset = 200;

    // Heights above SoftClipStart are compressed and approach SoftClipStart + SoftClipRange
    private const int SoftClipStart = 2048;
    private const int SoftClipRange = 2000;

    private int[] _heights;

    /// <summary>Initializes a flat heightmap at sea level.</summary>
    public HeightmapBuilder(int size)
    {
        Grid = new Grid(size);
        _heights = new int[Grid.CellCount];
    }

    /// <summary>Gets the grid that defines size and wrapping.</summary>
    public Grid Grid { get; }

    /// <summary>Gets or sets the height of a corner.</summary>
    public int this[Cell corner]
    {
        get
        {
            return _heights[Grid.GetIndex(corner)];
        }

        set
        {
            _heights[Grid.GetIndex(corner)] = value;
        }
    }

    /// <summary>Replaces all heights by row-major values.</summary>
    public void SetHeights(int[] heights)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(heights.Length, Grid.CellCount);
        _heights = heights;
    }

    /// <summary>Flattens the terrain around a cell. The effect fades out from half the radius on.</summary>
    public void Flatten(Cell center, FlattenBrush brush)
    {
        int radiusSquared = brush.Radius * brush.Radius;
        for (int y = -brush.Radius; y <= brush.Radius; y++)
        {
            for (int x = -brush.Radius; x <= brush.Radius; x++)
            {
                int distanceSquared = x * x + y * y;
                int weight = Math.Clamp((radiusSquared - distanceSquared) * 2 * One / radiusSquared, 0, One);
                Cell corner = center + new Cell(x, y);
                this[corner] += (BuildingHeight - this[corner]) * brush.Strength / 10 * weight / One;
            }
        }
    }

    /// <summary>Flattens a randomly curved path between two cells.</summary>
    public void CarvePath(Cell start, Cell end, FlattenBrush brush, DeterministicRandom random)
    {
        Cell delta = end - start;
        Cell previous = start;
        for (int i = 1; i < PathSegments; i++)
        {
            int offset = random.Next(2 * MaxPathOffset + 1) - MaxPathOffset;
            Cell next = new Cell(
                start.X + delta.X * i / PathSegments - delta.Y * offset / 1000,
                start.Y + delta.Y * i / PathSegments + delta.X * offset / 1000);
            CarveLine(previous, next, brush);
            previous = next;
        }

        CarveLine(previous, end, brush);
    }

    /// <summary>Applies the soft clipping of peaks and returns the finished heightmap.</summary>
    public Heightmap Build()
    {
        for (int i = 0; i < _heights.Length; i++)
        {
            int excess = _heights[i] - SoftClipStart;
            if (excess > 0)
            {
                _heights[i] = SoftClipStart + excess * SoftClipRange / (excess + SoftClipRange);
            }
        }

        return new Heightmap(Grid, _heights);
    }

    private void CarveLine(Cell start, Cell end, FlattenBrush brush)
    {
        Cell delta = end - start;
        int steps = Math.Max(Math.Max(Math.Abs(delta.X), Math.Abs(delta.Y)) / PathStepLength, 1);
        for (int i = 0; i <= steps; i++)
        {
            Flatten(start + new Cell(delta.X * i / steps, delta.Y * i / steps), brush);
        }
    }
}
