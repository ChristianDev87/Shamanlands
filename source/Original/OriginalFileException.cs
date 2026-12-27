namespace Shamanlands.Original;

/// <summary>A file of the original is missing or broken. The message is a German text for the player.</summary>
public sealed class OriginalFileException(string message, Exception? reason = null) : Exception(message, reason);
