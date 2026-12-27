namespace Shamanlands.Game;

/// <summary>
/// Converts variable frame times into a fixed number of simulation ticks (accumulator pattern).
/// </summary>
public sealed class FixedTimestep
{
    // Limits the catch-up after a long frame, for example while the window is being dragged
    private static readonly TimeSpan MaxFrameTime = TimeSpan.FromMilliseconds(250);

    private readonly TimeSpan _tickDuration;
    private TimeSpan _accumulator;

    /// <summary>Initializes the timestep.</summary>
    public FixedTimestep(int ticksPerSecond)
    {
        _tickDuration = TimeSpan.FromSeconds(1) / ticksPerSecond;
    }

    /// <summary>Gets the progress from the last tick to the next one, from 0 to 1, for interpolation.</summary>
    public double Alpha
    {
        get
        {
            return _accumulator / _tickDuration;
        }
    }

    /// <summary>Adds the time of a frame and returns the number of ticks to simulate.</summary>
    public int Update(TimeSpan frameTime)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(frameTime, TimeSpan.Zero);

        if (frameTime > MaxFrameTime)
        {
            frameTime = MaxFrameTime;
        }

        _accumulator += frameTime;
        int tickCount = (int)(_accumulator.Ticks / _tickDuration.Ticks);
        _accumulator -= tickCount * _tickDuration;
        return tickCount;
    }
}
