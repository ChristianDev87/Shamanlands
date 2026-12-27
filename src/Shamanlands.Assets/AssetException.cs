namespace Shamanlands.Assets;

/// <summary>The exception that is thrown when an original game file is missing or invalid.</summary>
public sealed class AssetException : Exception
{
    /// <summary>Initializes the exception.</summary>
    public AssetException(string fileName, string message, Exception? innerException = null)
        : base($"{fileName}: {message}", innerException)
    {
        FileName = fileName;
    }

    /// <summary>Gets the name of the file, relative to the installation directory.</summary>
    public string FileName { get; }
}
