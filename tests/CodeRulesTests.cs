using System.Reflection;
using System.Text.RegularExpressions;

namespace Shamanlands.Tests;

/// <summary>Rules of this project that the compiler does not know.</summary>
public sealed partial class CodeRulesTests
{
    private const int LongestFile = 400;

    // Endings of the files of the original game
    private static readonly string[] OriginalFiles = [".dat", ".ani", ".wad", ".spr", ".sdt", ".pal", ".hdr", ".lev"];
    private static readonly string[] TextFiles = [".cs", ".gdshader", ".gdshaderinc", ".md", ".json", ".yml", ".csproj"];
    private static readonly string[] SkippedFolders = ["build", "libraries", "bin", "obj"];

    private static readonly string ProjectFolder = Path.GetFullPath(
        Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>()
            .First(attribute => attribute.Key == "ProjectFolder").Value!);

    [Fact]
    public void Nothing_in_the_core_differs_between_two_computers()
    {
        // Floating point numbers, clocks, other sources of chance and threads
        Assert.Empty(LinesWith(Unpredictable(), Files("source/Core", ".cs")));
    }

    [Fact]
    public void No_file_is_longer_than_400_lines()
    {
        Assert.DoesNotContain(Files("", ".cs"), file => File.ReadLines(file).Count() > LongestFile);
    }

    [Fact]
    public void No_file_of_the_original_game_lies_in_this_project()
    {
        Assert.Empty(Files("", OriginalFiles));
    }

    [Fact]
    public void Texts_contain_no_long_dashes()
    {
        Assert.Empty(LinesWith(LongDash(), Files("", TextFiles)));
    }

    [Fact]
    public void No_path_of_one_particular_computer_is_noted()
    {
        Assert.Empty(LinesWith(DrivePath(), Files("", TextFiles)));
    }

    [Theory]
    [InlineData("float height;")]
    [InlineData("var watch = Stopwatch.StartNew();")]
    [InlineData("int number = Random.Shared.Next();")]
    public void The_rule_for_the_core_finds_what_it_should(string line)
    {
        Assert.Matches(Unpredictable(), line);
    }

    [GeneratedRegex(@"\b(float|double|decimal|DateTime|DateTimeOffset|Stopwatch|Random|Guid|HashCode|Thread|Task|Parallel)\b")]
    private static partial Regex Unpredictable();

    [GeneratedRegex("[\u2013\u2014]")]
    private static partial Regex LongDash();

    [GeneratedRegex(@"(?<![A-Za-z])[A-Z]:[\\/](?![\\/])\w")]
    private static partial Regex DrivePath();

    private static List<string> LinesWith(Regex pattern, IEnumerable<string> files)
    {
        var found = new List<string>();
        foreach (string file in files)
        {
            foreach ((int number, string line) in File.ReadLines(file).Index())
            {
                if (pattern.IsMatch(line) && !line.TrimStart().StartsWith("//", StringComparison.Ordinal))
                {
                    found.Add($"{Path.GetRelativePath(ProjectFolder, file)}:{number + 1}: {line.Trim()}");
                }
            }
        }

        return found;
    }

    private static IEnumerable<string> Files(string folder, params string[] endings) =>
        Directory.EnumerateFiles(Path.Combine(ProjectFolder, folder), "*", SearchOption.AllDirectories)
            .Where(file => endings.Contains(Path.GetExtension(file).ToLowerInvariant()))
            .Where(file => !Path.GetRelativePath(ProjectFolder, file)
                .Split(Path.DirectorySeparatorChar)
                .Any(part => SkippedFolders.Contains(part) || part.StartsWith('.') || part.StartsWith("cmake", StringComparison.Ordinal)));
}
