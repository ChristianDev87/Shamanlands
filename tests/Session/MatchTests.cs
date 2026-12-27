using Shamanlands.Core;
using Shamanlands.Session;

namespace Shamanlands.Tests;

public sealed class MatchTests
{
    [Fact]
    public void A_match_only_advances_with_time()
    {
        var match = new Match(new RandomMap(Size: 128, Tribes: 2, Number: 1, MapKind.HillCountry).Create(), 7);
        match.PassTime(TimeSpan.FromMilliseconds(10));
        Assert.Equal(0, match.World.Tick);
        match.PassTime(TimeSpan.FromMilliseconds(80));
        Assert.Equal(1, match.World.Tick);
    }
}
