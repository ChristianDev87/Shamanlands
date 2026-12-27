using Shamanlands.Core;

namespace Shamanlands.Tests;

public sealed class WorldTests
{
    private static readonly RandomMap Map = new(Size: 128, Tribes: 2, Number: 1, MapKind.HillCountry);

    [Fact]
    public void The_same_seed_leads_to_the_same_game()
    {
        var first = new World(Map.Create(), 7);
        var second = new World(Map.Create(), 7);
        for (int i = 0; i < 100; i++)
        {
            first.Advance();
            second.Advance();
            Assert.Equal(first.Checksum(), second.Checksum());
        }

        Assert.Equal(100, first.Tick);
    }

    [Fact]
    public void The_checksum_tells_different_states_apart()
    {
        var world = new World(Map.Create(), 7);
        ulong atStart = world.Checksum();
        world.Advance();
        Assert.NotEqual(atStart, world.Checksum());
        Assert.NotEqual(atStart, new World(Map.Create(), 8).Checksum());
    }
}
