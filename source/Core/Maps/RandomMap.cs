namespace Shamanlands.Core;

/// <summary>Describes a random map. The same description always gives the same map.</summary>
/// <param name="Size">Cells per side: 128, 256 or 512.</param>
/// <param name="Tribes">From 1 to 8.</param>
/// <param name="Number">Another number gives another map.</param>
/// <param name="Kind">Basic shape.</param>
public readonly record struct RandomMap(int Size, int Tribes, ulong Number, MapKind Kind)
{
    private const int SmallestSize = 128;
    private const int LargestSize = 512;
    private const int MostTribes = 8;

    // Otherwise the kind and the first number of the map itself would depend on each other
    private const ulong SequenceForKinds = 0x4B41;

    /// <summary>For players who do not choose a kind: the number of the map decides.</summary>
    public static MapKind KindByChance(ulong mapNumber)
    {
        MapKind[] kinds = Enum.GetValues<MapKind>();
        return kinds[new RandomSequence(mapNumber ^ SequenceForKinds).Below(kinds.Length)];
    }

    /// <summary>
    /// Creates the map. Except on islands every start can be reached from every other one on foot.
    /// </summary>
    public MapLayout Create()
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(Size, SmallestSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Size, LargestSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(Tribes, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Tribes, MostTribes);
        var random = new RandomSequence(Number);
        var relief = new Relief(Size);
        var land = new LandMaker(relief, random);
        IReadOnlyList<Cell> starts = Kind switch
        {
            MapKind.HillCountry => land.HillCountry(Tribes),
            MapKind.Islands => new IslandMaker(relief, random).Shape(Tribes),
            MapKind.Mountains => land.Mountains(Tribes),
            MapKind.Lakeland => land.Lakeland(Tribes),
            MapKind.RingSea => land.RingSea(Tribes),
            _ => throw new InvalidOperationException($"No such kind of map: {Kind}"),
        };
        return new MapLayout(relief.Finish(), starts);
    }
}
