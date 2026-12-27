using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Simulation;

namespace Shamanlands.Tests.Core;

public sealed class WorldTests
{
    private static readonly GameMap Map =
        MapGenerator.Generate(new MapGeneratorSettings(size: 128, tribeCount: 2, seed: 1, MapType.Hills));

    [Fact]
    public void Tick_SameSeed_ProducesSameChecksums()
    {
        World first = new World(Map, seed: 7);
        World second = new World(Map, seed: 7);

        for (int i = 0; i < 100; i++)
        {
            first.Tick();
            second.Tick();
            Assert.Equal(first.ComputeChecksum(), second.ComputeChecksum());
        }
    }

    [Fact]
    public void ComputeChecksum_DifferentState_ReturnsDifferentValue()
    {
        World world = new World(Map, seed: 7);
        ulong initialChecksum = world.ComputeChecksum();

        world.Tick();

        Assert.NotEqual(initialChecksum, world.ComputeChecksum());
        Assert.NotEqual(initialChecksum, new World(Map, seed: 8).ComputeChecksum());
    }
}
