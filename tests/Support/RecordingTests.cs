namespace Shamanlands.Tests;

public sealed class RecordingTests
{
    [Fact]
    public void A_recording_returns_values_by_scene_step_and_part()
    {
        var recording = Recording.FromLines(["map1 5 heights=ff starts=a", "map2 5 heights=1"]);
        Assert.Equal(255UL, recording.Value("map1", 5, "heights"));
        Assert.Equal(10UL, recording.Value("map1", 5, "starts"));
        Assert.Equal(1UL, recording.Value("map2", 5, "heights"));
        Assert.Throws<KeyNotFoundException>(() => recording.Value("map2", 6, "heights"));
    }

    [Theory]
    [InlineData("map1 five heights=ff")]
    [InlineData("map1 5 heights")]
    [InlineData("map1 5 heights=xy")]
    public void Broken_recordings_are_reported_not_ignored(string line)
    {
        Assert.ThrowsAny<Exception>(() => Recording.FromLines([line]));
    }

    [Fact]
    public void A_missing_recording_is_reported()
    {
        Assert.Throws<FileNotFoundException>(() => Recording.Load("missing.txt"));
    }
}
