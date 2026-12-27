namespace Shamanlands.Session;

/// <summary>
/// Turns the uneven time between two pictures into even ticks. This way the speed of the game never depends on the
/// graphics card.
/// </summary>
public sealed class TickClock(int ticksPerSecond)
{
    // After a long pause, for example while the window is dragged, the game does not try to catch up with everything
    private static readonly TimeSpan LongestStep = TimeSpan.FromMilliseconds(250);

    private readonly TimeSpan _tickLength = TimeSpan.FromSeconds(1) / ticksPerSecond;
    private TimeSpan _waiting;

    /// <summary>
    /// How far it is from the last tick to the next one, 0 to 999 thousandths. The display glides in between.
    /// </summary>
    public int ThousandthsToNext => (int)(_waiting.Ticks * 1000 / _tickLength.Ticks);

    /// <summary>Time has passed. Returns how many ticks are due now.</summary>
    public int Pass(TimeSpan time)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(time, TimeSpan.Zero);
        _waiting += time < LongestStep ? time : LongestStep;
        int due = (int)(_waiting.Ticks / _tickLength.Ticks);
        _waiting -= due * _tickLength;
        return due;
    }
}
