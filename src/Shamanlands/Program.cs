using System.Diagnostics;
using Shamanlands.Client;

namespace Shamanlands;

/// <summary>Entry point of the application.</summary>
internal static class Program
{
    // Windows dialogs require a single-threaded apartment
    [STAThread]
    private static void Main(string[] args)
    {
        using GodotEngine engine = new GodotEngine(args);
        GameClient client = new GameClient(engine.Window);
        Stopwatch stopwatch = Stopwatch.StartNew();
        TimeSpan previousTime = stopwatch.Elapsed;
        while (engine.RenderFrame())
        {
            TimeSpan currentTime = stopwatch.Elapsed;
            client.Update(currentTime - previousTime);
            previousTime = currentTime;
        }
    }
}
