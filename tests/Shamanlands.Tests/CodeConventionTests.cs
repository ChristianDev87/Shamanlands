using System.Reflection;
using System.Text.RegularExpressions;

namespace Shamanlands.Tests;

/// <summary>Checks project conventions that are not covered by the compiler and its analyzers.</summary>
public sealed partial class CodeConventionTests
{
    private const int MaxFileLength = 400;

    private static readonly string[] OriginalFileExtensions = { ".dat", ".ani", ".wad", ".spr", ".sdt", ".pal", ".hdr", ".lev" };
    private static readonly string[] TextFileExtensions =
    {
        ".cs", ".gdshader", ".gdshaderinc", ".md", ".json", ".yml", ".csproj",
    };
    private static readonly string[] ExcludedDirectories = { "build", "bin", "obj" };

    private static readonly string RepositoryRoot = Path.GetFullPath(
        Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>()
            .First(attribute => attribute.Key == "RepositoryRoot").Value!);

    [Fact]
    public void Core_SourceFiles_AreDeterministic()
    {
        Assert.Empty(FindMatches(NonDeterministicType(), GetFiles("src/Shamanlands.Core", ".cs")));
    }

    [Fact]
    public void SourceFiles_DoNotContainShorthandSyntax()
    {
        Assert.Empty(FindMatches(ShorthandSyntax(), GetFiles("src", ".cs")));
    }

    [Fact]
    public void SourceFiles_Length_IsLimited()
    {
        Assert.DoesNotContain(GetFiles("", ".cs"), file => File.ReadLines(file).Count() > MaxFileLength);
    }

    [Fact]
    public void Repository_DoesNotContainOriginalFiles()
    {
        Assert.Empty(GetFiles("", OriginalFileExtensions));
    }

    [Fact]
    public void TextFiles_DoNotContainLongDashes()
    {
        Assert.Empty(FindMatches(LongDash(), GetFiles("", TextFileExtensions)));
    }

    [Fact]
    public void TextFiles_DoNotContainAbsolutePaths()
    {
        Assert.Empty(FindMatches(AbsolutePath(), GetFiles("", TextFileExtensions)));
    }

    [Theory]
    [InlineData("float height;")]
    [InlineData("var watch = Stopwatch.StartNew();")]
    [InlineData("int number = Random.Shared.Next();")]
    public void NonDeterministicType_ForbiddenCode_IsDetected(string line)
    {
        Assert.Matches(NonDeterministicType(), line);
    }

    [GeneratedRegex(@"\b(float|double|decimal|DateTime|DateTimeOffset|Stopwatch|Random|Guid|HashCode|Thread|Task|Parallel)\b")]
    private static partial Regex NonDeterministicType();

    [Theory]
    [InlineData("public int Count => _count;")]
    [InlineData("int max = a > b ? a : b;")]
    [InlineData("int[] values = [1, 2];")]
    [InlineData("public record Point(int X, int Y);")]
    [InlineData("Point next = point with { X = 1 };")]
    public void ShorthandSyntax_Shorthand_IsDetected(string line)
    {
        Assert.Matches(ShorthandSyntax(), line);
    }

    [Theory]
    [InlineData("public GameInstallation? Find()")]
    [InlineData("[LibraryImport(\"user32\")]")]
    [InlineData("public readonly record struct Cell")]
    [InlineData("int first = values[0];")]
    public void ShorthandSyntax_RegularCode_IsNotDetected(string line)
    {
        Assert.DoesNotMatch(ShorthandSyntax(), line);
    }

    // Expression bodies and lambdas, conditional operators, collection expressions, positional records, with expressions
    [GeneratedRegex(@"=>|\s\?\s|\?\?|\?\.|=\s*\[|\(\[|\brecord (struct )?\w+\(|\bwith \{")]
    private static partial Regex ShorthandSyntax();

    [GeneratedRegex("[\u2013\u2014]")]
    private static partial Regex LongDash();

    [GeneratedRegex(@"(?<![A-Za-z])[A-Z]:[\\/](?![\\/])\w")]
    private static partial Regex AbsolutePath();

    private static List<string> FindMatches(Regex pattern, IEnumerable<string> files)
    {
        List<string> matches = new List<string>();
        foreach (string file in files)
        {
            foreach ((int number, string line) in File.ReadLines(file).Index())
            {
                if (pattern.IsMatch(line) && !line.TrimStart().StartsWith("//", StringComparison.Ordinal))
                {
                    matches.Add($"{Path.GetRelativePath(RepositoryRoot, file)}:{number + 1}: {line.Trim()}");
                }
            }
        }

        return matches;
    }

    private static IEnumerable<string> GetFiles(string directory, params string[] extensions)
    {
        return Directory.EnumerateFiles(Path.Combine(RepositoryRoot, directory), "*", SearchOption.AllDirectories)
            .Where(file => extensions.Contains(Path.GetExtension(file).ToLowerInvariant()))
            .Where(file => !Path.GetRelativePath(RepositoryRoot, file)
                .Split(Path.DirectorySeparatorChar)
                .Any(part => ExcludedDirectories.Contains(part) || part.StartsWith('.')));
    }
}
