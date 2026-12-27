namespace Shamanlands.Core;

/// <summary>
/// Shapes connected land, where every tribe can reach every other one on foot. For islands see
/// <see cref="IslandMaker"/>. All public methods return where the tribes start.
/// </summary>
internal sealed class LandMaker(Relief relief, RandomSequence random)
{
    private const int One = 1024;

    private const int MountainMeanHeight = 900;
    private const int RidgeHeight = 1700;

    private const int SeaFloor = -800;
    private const int SeaRadiusPercent = 22;

    // Room for the path between the sea and the line from one start to the next
    private const int ShoreWidth = 6;

    // The distance from the middle is measured in fractions of a cell, the shore falls off within eight cells
    private const int Fractions = 64;
    private const int ShoreSlope = 8 * Fractions;

    private static readonly Levelling StartLevelling = new(Radius: 26, Pull: 8);
    private static readonly Levelling PathLevelling = new(Radius: 8, Pull: 3);
    private static readonly Levelling MountainPathLevelling = new(Radius: 9, Pull: 4);
    private static readonly Levelling ShorePathLevelling = new(Radius: 8, Pull: 4);

    private readonly int _size = relief.Grid.Size;
    private readonly Cell _middle = new(relief.Grid.Size / 2, relief.Grid.Size / 2);

    /// <summary>Connected land with hills.</summary>
    public IReadOnlyList<Cell> HillCountry(int tribes)
    {
        IReadOnlyList<Cell> starts = StartPlaces.OnCircle(_size, tribes, random);
        RollLand(new Waves(Count: _size / 32, Height: 3600, KeptPercent: 45), 1500);
        ConnectWithMiddle(starts, PathLevelling);
        LevelStarts(starts);
        return starts;
    }

    /// <summary>Flat land with many lakes.</summary>
    public IReadOnlyList<Cell> Lakeland(int tribes)
    {
        IReadOnlyList<Cell> starts = StartPlaces.OnCircle(_size, tribes, random);
        RollLand(new Waves(Count: _size / 16, Height: 3000, KeptPercent: 45), 750);
        ConnectWithMiddle(starts, PathLevelling);
        LevelStarts(starts);
        return starts;
    }

    /// <summary>Ridges with paths through them.</summary>
    public IReadOnlyList<Cell> Mountains(int tribes)
    {
        IReadOnlyList<Cell> starts = StartPlaces.OnCircle(_size, tribes, random);
        int[] ridges = new Waves(Count: _size / 32, Height: 3000, KeptPercent: 50).Create(_size, random);
        int[] heights = new Waves(Count: _size / 64, Height: 1500, KeptPercent: 50).Create(_size, random);
        for (int i = 0; i < heights.Length; i++)
        {
            // Where the waves pass through zero there is a ridge
            int ridge = Math.Max(RidgeHeight - Math.Abs(ridges[i]) * 2, 0);
            heights[i] += MountainMeanHeight + ridge * 17 / 10;
        }

        relief.Replace(heights);
        ConnectWithMiddle(starts, MountainPathLevelling);
        LevelStarts(starts);
        return starts;
    }

    /// <summary>A sea in the middle, land all around.</summary>
    public IReadOnlyList<Cell> RingSea(int tribes)
    {
        IReadOnlyList<Cell> starts = StartPlaces.OnCircle(_size, tribes, random);
        RollLand(new Waves(Count: _size / 32, Height: 2600, KeptPercent: 45), 1700);
        FloodMiddle(SeaRadius(starts));
        ConnectAroundSea(starts);
        LevelStarts(starts);
        return starts;
    }

    private void RollLand(Waves waves, int meanHeight)
    {
        int[] heights = waves.Create(_size, random);
        for (int i = 0; i < heights.Length; i++)
        {
            heights[i] += meanHeight;
        }

        relief.Replace(heights);
    }

    private void ConnectWithMiddle(IReadOnlyList<Cell> starts, Levelling path)
    {
        foreach (Cell start in starts)
        {
            relief.CarvePath(start, _middle, path, random);
        }
    }

    private void LevelStarts(IReadOnlyList<Cell> starts)
    {
        foreach (Cell start in starts)
        {
            relief.Level(start, StartLevelling);
        }
    }

    private int SeaRadius(IReadOnlyList<Cell> starts)
    {
        // With one or two tribes no path leads past the sea on this side
        int limit = _size / 4;
        if (starts.Count > 2)
        {
            limit = _size;
            for (int i = 0; i < starts.Count; i++)
            {
                Cell next = starts[(i + 1) % starts.Count];
                Cell between = new Cell((starts[i].X + next.X) / 2, (starts[i].Y + next.Y) / 2) - _middle;
                limit = Math.Min(limit, Length(between));
            }
        }

        return Math.Min(_size * SeaRadiusPercent / 100, limit - ShoreWidth);
    }

    private void FloodMiddle(int radius)
    {
        int[] shore = new Waves(Count: _size / 32, Height: 1100, KeptPercent: 60).Create(_size, random);
        for (int y = 0; y < _size; y++)
        {
            for (int x = 0; x < _size; x++)
            {
                var corner = new Cell(x, y);
                int shift = shore[relief.Grid.Index(corner)] * _size / 256 * 2 / 3;
                int distance = Length(corner - _middle) * Fractions + shift;
                int strength = Math.Clamp((radius * Fractions - distance) * One / ShoreSlope, 0, One);
                relief[corner] += (SeaFloor - relief[corner]) * strength / One;
            }
        }
    }

    private void ConnectAroundSea(IReadOnlyList<Cell> starts)
    {
        if (starts.Count == 2)
        {
            // They face each other. Their path leads away from the sea across the edge of the map, where the other
            // start comes up again
            Cell outwards = starts[0] - _middle;
            Cell goal = starts[1] + new Cell(BeyondEdge(outwards.X), BeyondEdge(outwards.Y));
            relief.CarvePath(starts[0], goal, ShorePathLevelling, random);
            return;
        }

        for (int i = 0; i < starts.Count; i++)
        {
            relief.CarvePath(starts[i], starts[(i + 1) % starts.Count], ShorePathLevelling, random);
        }
    }

    private int BeyondEdge(int fromMiddle) => Math.Abs(fromMiddle) > _size / 8 ? Math.Sign(fromMiddle) * _size : 0;

    private static int Length(Cell way) => (int)WholeNumbers.SquareRoot(way.X * way.X + way.Y * way.Y);
}
