using Shamanlands.Original;

namespace Shamanlands.Tests;

public sealed class StartViewTests
{
    [Fact]
    public void The_start_view_lies_at_the_end_of_the_map_header()
    {
        byte[] file = new byte[616];
        byte[] end = [42, 166, 120, 4];
        end.CopyTo(file, 612);
        Assert.Equal(new StartView(X: 21 * 512, Y: (128 - 83) * 512, Direction: 1144), StartView.Read(file));
    }

    [Fact]
    public void Many_missions_have_no_start_view()
    {
        Assert.Null(StartView.Read(new byte[616]));
    }

    [Fact]
    public void A_header_that_is_too_short_is_reported()
    {
        Assert.Throws<OriginalFileException>(() => StartView.Read(new byte[600]));
    }
}
