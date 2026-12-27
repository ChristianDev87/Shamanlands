namespace Shamanlands.Tests.Recordings;

/// <summary>Loads recordings from the Recordings directory.</summary>
internal static class RecordingLoader
{
    /// <summary>Loads a recording.</summary>
    public static Recording Load(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Recordings", fileName);
        return new Recording(File.ReadLines(path));
    }
}
