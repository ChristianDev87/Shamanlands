using Shamanlands.Core;

namespace Shamanlands.Tests;

public sealed class RandomSequenceTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(ulong.MaxValue)]
    public void The_sequence_is_the_same_as_in_the_old_project(ulong seed)
    {
        var recording = Recording.Load("chance.txt");
        var random = new RandomSequence(seed);
        for (int step = 0; step < 20; step++)
        {
            Assert.Equal(recording.Value($"seed{seed}", step, "below1000"), (ulong)random.Below(1000));
        }
    }

    [Fact]
    public void Random_numbers_stay_below_the_limit()
    {
        var random = new RandomSequence(1);
        for (int i = 0; i < 1000; i++)
        {
            Assert.InRange(random.Below(3), 0, 2);
        }
    }
}
