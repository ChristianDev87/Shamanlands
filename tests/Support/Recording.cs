using System.Globalization;

namespace Shamanlands.Tests;

/// <summary>What the old project did, written down by its recorder. The tests compare the new code with it.</summary>
internal sealed class Recording
{
    private readonly Dictionary<(string Scene, int Step, string Part), ulong> _values = [];

    /// <summary>Reads a file from tests/Recordings.</summary>
    public static Recording Load(string fileName) =>
        FromLines(File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Recordings", fileName)));

    /// <summary>
    /// Understands the lines of such a file: scene, step, then the parts as name=value with 16 digits.
    /// </summary>
    public static Recording FromLines(IEnumerable<string> lines)
    {
        var recording = new Recording();
        foreach (string line in lines)
        {
            string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int step = int.Parse(words[1], NumberStyles.None, CultureInfo.InvariantCulture);
            foreach (string word in words[2..])
            {
                string[] part = word.Split('=');
                ulong value = ulong.Parse(part[1], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
                recording._values.Add((words[0], step, part[0]), value);
            }
        }

        return recording;
    }

    /// <summary>The recorded value. A place that was never recorded is an error in the test.</summary>
    public ulong Value(string scene, int step, string part) => _values[(scene, step, part)];
}
