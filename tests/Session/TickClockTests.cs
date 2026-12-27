using Shamanlands.Session;

namespace Shamanlands.Tests;

public sealed class TickClockTests
{
    [Theory]
    [InlineData(20)]
    [InlineData(60)]
    [InlineData(1000)]
    public void The_game_runs_at_the_same_speed_at_any_frame_rate(int picturesPerSecond)
    {
        var clock = new TickClock(12);
        int ticks = 0;
        for (int i = 0; i < picturesPerSecond * 10; i++)
        {
            ticks += clock.Pass(TimeSpan.FromSeconds(1) / picturesPerSecond);
        }

        // What is lost to rounding may push the last tick into the next second
        Assert.InRange(ticks, 119, 120);
    }

    [Fact]
    public void After_a_long_pause_the_game_catches_up_at_most_a_quarter_of_a_second()
    {
        Assert.Equal(3, new TickClock(12).Pass(TimeSpan.FromMinutes(1)));
    }

    [Fact]
    public void The_progress_to_the_next_tick_grows_and_then_starts_over()
    {
        var clock = new TickClock(10);
        Assert.Equal(0, clock.Pass(TimeSpan.FromMilliseconds(50)));
        Assert.Equal(500, clock.ThousandthsToNext);
        Assert.Equal(1, clock.Pass(TimeSpan.FromMilliseconds(50)));
        Assert.Equal(0, clock.ThousandthsToNext);
    }
}
