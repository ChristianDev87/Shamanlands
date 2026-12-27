using System.Buffers.Binary;
using Shamanlands.Original;

namespace Shamanlands.Tests;

public sealed class ViewLevelTests
{
    private const int BlockLength = 94;

    [Fact]
    public void The_closest_level_comes_from_the_fourth_block_of_the_camera_file()
    {
        byte[] file = new byte[5 * BlockLength];
        Span<byte> block = file.AsSpan(3 * BlockLength);
        BinaryPrimitives.WriteInt32LittleEndian(block, 300);
        BinaryPrimitives.WriteInt32LittleEndian(block[8..], 6400);
        BinaryPrimitives.WriteInt32LittleEndian(block[16..], 2560);
        BinaryPrimitives.WriteInt32LittleEndian(block[32..], 2048 - 100);
        BinaryPrimitives.WriteInt16LittleEndian(block[44..], -16);
        IReadOnlyList<ViewLevel> levels = ViewLevel.ReadAll(file);
        Assert.Equal(3, levels.Count);
        Assert.Equal(new ViewLevel(Tilt: 100, FocalLength: 6400, Bend: 300, Distance: 2560, ShiftDown: -16), levels[0]);
        Assert.Equal(default, levels[1]);
    }

    [Fact]
    public void A_camera_file_that_is_too_short_is_reported()
    {
        Assert.Throws<OriginalFileException>(() => ViewLevel.ReadAll(new byte[10]));
    }

    // Only where the original is installed, never on GitHub
    [Fact]
    public void The_installed_original_looks_down_more_steeply_from_level_to_level()
    {
        var installation = Installation.Find();
        Assert.SkipWhen(installation is null, "The original is not installed");
        IReadOnlyList<ViewLevel> levels = ViewLevel.ReadAll(installation.Read("data/VCONFIG0.DAT"));
        Assert.True(levels[0].Tilt < levels[1].Tilt);
        Assert.True(levels[1].Tilt < levels[2].Tilt);
        Assert.Equal(0, levels[2].Bend);
    }
}
