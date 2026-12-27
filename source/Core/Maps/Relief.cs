namespace Shamanlands.Core;

/// <summary>The ground of a random map while it is being shaped. It begins at water level.</summary>
internal sealed class Relief(int mapSize)
{
    // The numbers here, in LandMaker and in IslandMaker are an own decision, found by looking at many maps
    private const int One = 1024;
    private const int BuildingHeight = 1500;

    // A path bends at the points in between, by at most a fifth of its length
    private const int PathLegs = 4;
    private const int LargestBend = 200;
    private const int CellsPerStep = 3;

    // Above this height peaks only grow slowly, and never by more than SoftHeight
    private const int PeakHeight = 2048;
    private const int SoftHeight = 2000;

    private int[] _heights = new int[mapSize * mapSize];

    /// <summary>Size of the map and how it wraps around.</summary>
    public Grid Grid { get; } = new(mapSize);

    /// <summary>Height of a corner.</summary>
    public int this[Cell corner]
    {
        get => _heights[Grid.Index(corner)];
        set => _heights[Grid.Index(corner)] = value;
    }

    /// <summary>Begins anew with these heights, row by row.</summary>
    public void Replace(int[] heights)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(heights.Length, Grid.CellCount);
        _heights = heights;
    }

    /// <summary>Draws the ground around a cell towards building height, less and less towards the rim.</summary>
    public void Level(Cell middle, Levelling levelling)
    {
        int radius = levelling.Radius;
        int rim = radius * radius;
        for (int y = -radius; y <= radius; y++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                // The full strength reaches halfway out, beyond the rim nothing changes
                int distance = x * x + y * y;
                int strength = Math.Clamp((rim - distance) * 2 * One / rim, 0, One);
                Cell corner = middle + new Cell(x, y);
                this[corner] += (BuildingHeight - this[corner]) * levelling.Pull / 10 * strength / One;
            }
        }
    }

    /// <summary>Levels a winding path from one cell to the other.</summary>
    public void CarvePath(Cell from, Cell to, Levelling levelling, RandomSequence random)
    {
        Cell way = to - from;
        Cell begin = from;
        for (int leg = 1; leg < PathLegs; leg++)
        {
            int bend = random.Below(2 * LargestBend + 1) - LargestBend;
            var end = new Cell(
                from.X + way.X * leg / PathLegs - way.Y * bend / 1000,
                from.Y + way.Y * leg / PathLegs + way.X * bend / 1000);
            CarveLeg(begin, end, levelling);
            begin = end;
        }

        CarveLeg(begin, to, levelling);
    }

    /// <summary>Rounds off the highest peaks, after that the ground is ready for a game.</summary>
    public Terrain Finish()
    {
        for (int i = 0; i < _heights.Length; i++)
        {
            int above = _heights[i] - PeakHeight;
            if (above > 0)
            {
                _heights[i] = PeakHeight + above * SoftHeight / (above + SoftHeight);
            }
        }

        return new Terrain(Grid, _heights);
    }

    private void CarveLeg(Cell from, Cell to, Levelling levelling)
    {
        Cell way = to - from;
        int steps = Math.Max(Math.Max(Math.Abs(way.X), Math.Abs(way.Y)) / CellsPerStep, 1);
        for (int i = 0; i <= steps; i++)
        {
            Level(from + new Cell(way.X * i / steps, way.Y * i / steps), levelling);
        }
    }
}
