using Shamanlands.Core.Common;
using Shamanlands.Tests.Recordings;

namespace Shamanlands.Tests.Core;

public sealed class DeterministicRandomTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(ulong.MaxValue)]
    public void Next_GivenSeed_MatchesRecording(ulong seed)
    {
        Recording recording = RecordingLoader.Load("chance.txt");
        DeterministicRandom random = new DeterministicRandom(seed);

        for (int step = 0; step < 20; step++)
        {
            Assert.Equal(recording.GetValue($"seed{seed}", step, "below1000"), (ulong)random.Next(1000));
        }
    }

    [Fact]
    public void Next_ManyCalls_StaysInRange()
    {
        DeterministicRandom random = new DeterministicRandom(1);

        for (int i = 0; i < 1000; i++)
        {
            Assert.InRange(random.Next(3), 0, 2);
        }
    }
}
