namespace Shamanlands.Tests.Recordings;

public sealed class RecordingTests
{
    [Fact]
    public void GetValue_RecordedValue_ReturnsValue()
    {
        Recording recording = new Recording(new string[] { "map1 5 heights=ff starts=a", "map2 5 heights=1" });

        Assert.Equal(255UL, recording.GetValue("map1", 5, "heights"));
        Assert.Equal(10UL, recording.GetValue("map1", 5, "starts"));
        Assert.Equal(1UL, recording.GetValue("map2", 5, "heights"));
    }

    [Fact]
    public void GetValue_UnknownStep_ThrowsKeyNotFoundException()
    {
        Recording recording = new Recording(new string[] { "map1 5 heights=ff" });

        Assert.Throws<KeyNotFoundException>(() => recording.GetValue("map1", 6, "heights"));
    }

    [Theory]
    [InlineData("map1 five heights=ff")]
    [InlineData("map1 5 heights")]
    [InlineData("map1 5 heights=xy")]
    public void Constructor_InvalidLine_Throws(string line)
    {
        Assert.ThrowsAny<Exception>(() => new Recording(new string[] { line }));
    }
}
