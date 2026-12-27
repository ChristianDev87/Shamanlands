using Shamanlands.Game;

namespace Shamanlands.Tests.Game;

public sealed class FixedTimestepTests
{
    [Theory]
    [InlineData(20)]
    [InlineData(60)]
    [InlineData(1000)]
    public void Update_AnyFrameRate_ReturnsSameTickCount(int framesPerSecond)
    {
        FixedTimestep timestep = new FixedTimestep(ticksPerSecond: 12);

        int tickCount = 0;
        for (int i = 0; i < framesPerSecond * 10; i++)
        {
            tickCount += timestep.Update(TimeSpan.FromSeconds(1) / framesPerSecond);
        }

        // Rounding can delay the last tick
        Assert.InRange(tickCount, 119, 120);
    }

    [Fact]
    public void Update_LongFrame_LimitsCatchUp()
    {
        FixedTimestep timestep = new FixedTimestep(ticksPerSecond: 12);

        Assert.Equal(3, timestep.Update(TimeSpan.FromMinutes(1)));
    }

    [Fact]
    public void Alpha_HalfTick_ReturnsHalf()
    {
        FixedTimestep timestep = new FixedTimestep(ticksPerSecond: 10);

        timestep.Update(TimeSpan.FromMilliseconds(50));

        Assert.Equal(0.5, timestep.Alpha, precision: 6);
    }
}
