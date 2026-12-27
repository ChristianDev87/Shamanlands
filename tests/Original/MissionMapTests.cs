using Shamanlands.Original;

namespace Shamanlands.Tests;

public sealed class MissionMapTests
{
    private const int FirstThing = 81987;
    private const int FileLength = FirstThing + 55 * 2000;

    [Fact]
    public void Rows_of_an_original_map_are_turned_round()
    {
        byte[] file = new byte[FileLength];
        // Second row of the file, third corner: 0x0102 high
        file[(128 + 2) * 2] = 0x02;
        file[(128 + 2) * 2 + 1] = 0x01;
        var map = MissionMap.Read(file);
        Assert.Equal(0x0102, map.Heights[127 * 128 + 2]);
        Assert.Equal(0, map.Heights[128 + 2]);
    }

    [Fact]
    public void Shamans_are_sorted_by_tribe()
    {
        byte[] file = new byte[FileLength];
        // Kind, class, tribe and the place: cell 5, 3 and a half of the file
        byte[] second = [7, 1, 1, 0x80, 0x0A, 0x80, 0x06];
        byte[] first = [7, 1, 0, 0, 2, 0, 0];
        second.CopyTo(file, FirstThing);
        first.CopyTo(file, FirstThing + 55);
        Assert.Equal([new Shaman(0, 512, 0), new Shaman(1, 0x0A80, 65536 - 0x0680)], MissionMap.Read(file).Shamans);
    }

    [Fact]
    public void A_map_that_is_too_short_is_reported()
    {
        Assert.Throws<OriginalFileException>(() => MissionMap.Read(new byte[100]));
    }
}
