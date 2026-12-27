using System.Diagnostics;
using Shamanlands.View;

namespace Shamanlands.App;

/// <summary>Here everything begins.</summary>
internal static class Program
{
    /// <summary>
    /// Godot is a library that is loaded and driven from here, not the other way round. Windows only offers its own
    /// dialogs to a program that begins with a single thread.
    /// </summary>
    [STAThread]
    private static void Main(string[] arguments)
    {
        using var engine = new GodotEngine(arguments);
        var game = new Game(engine.Window);
        long before = Stopwatch.GetTimestamp();
        while (engine.ShowNextPicture())
        {
            long now = Stopwatch.GetTimestamp();
            game.Advance(Stopwatch.GetElapsedTime(before, now));
            before = now;
        }
    }
}
