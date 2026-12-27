using Shamanlands.Core.MapGeneration;
using Shamanlands.Game;

namespace Shamanlands.Tests.Game;

public sealed class GameSessionTests
{
    [Fact]
    public void Update_FrameTimes_AdvancesWorldInTicks()
    {
        GameMap map = MapGenerator.Generate(new MapGeneratorSettings(size: 128, tribeCount: 2, seed: 1, MapType.Hills));
        GameSession session = new GameSession(map, seed: 7);

        session.Update(TimeSpan.FromMilliseconds(10));
        Assert.Equal(0, session.World.CurrentTick);

        session.Update(TimeSpan.FromMilliseconds(80));
        Assert.Equal(1, session.World.CurrentTick);
    }
}
