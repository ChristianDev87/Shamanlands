using System.Globalization;

namespace Shamanlands.Tests.Recordings;

/// <summary>Reference values that were recorded with the predecessor of this project.</summary>
internal sealed class Recording
{
    private readonly Dictionary<(string Scene, int Step, string Name), ulong> _values =
        new Dictionary<(string Scene, int Step, string Name), ulong>();

    /// <summary>Initializes the recording from lines in the format "scene step name=value name=value".</summary>
    public Recording(IEnumerable<string> lines)
    {
        foreach (string line in lines)
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string scene = parts[0];
            int step = int.Parse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture);
            foreach (string part in parts.Skip(2))
            {
                string[] pair = part.Split('=');
                ulong value = ulong.Parse(pair[1], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
                _values.Add((scene, step, pair[0]), value);
            }
        }
    }

    /// <summary>Returns a recorded value.</summary>
    /// <exception cref="KeyNotFoundException">The value was not recorded.</exception>
    public ulong GetValue(string scene, int step, string name)
    {
        return _values[(scene, step, name)];
    }
}
