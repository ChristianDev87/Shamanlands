using Shamanlands.Original;

namespace Shamanlands.Tests;

public sealed class InstallationTests : IDisposable
{
    // Umlauts are common in the names of folders
    private readonly string _folder = Directory.CreateTempSubdirectory("shamanlands-ä-").FullName;

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    [Theory]
    [InlineData("")]
    [InlineData("app")]
    public void The_original_is_found_in_a_chosen_folder_and_in_an_unpacked_installer(string inner)
    {
        PretendOriginalIn(Path.Combine(_folder, inner));
        var installation = Installation.InFolder(_folder);
        Assert.NotNull(installation);
        Assert.Equal(2, installation.Read("data/VCONFIG0.DAT").Length);
        Assert.Throws<OriginalFileException>(() => installation.Read("data/missing.dat"));
    }

    [Fact]
    public void Any_other_folder_is_not_taken_for_the_original()
    {
        Assert.Null(Installation.InFolder(_folder));
        Assert.Null(Installation.InFolder("/no/such/folder"));
    }

    // Looks like the original, but only as far as needed
    private static void PretendOriginalIn(string folder)
    {
        string[] files = ["levels/levl2001.dat", "data/VCONFIG0.DAT", "objects/OBJS0-0.DAT"];
        foreach (string file in files.Select(name => Path.Combine(folder, name)))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, "ab");
        }
    }
}
