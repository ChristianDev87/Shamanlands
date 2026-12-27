using System.Runtime.InteropServices;
using Godot;

namespace Shamanlands;

/// <summary>Hosts the Godot engine in this process. Only one instance can exist at a time.</summary>
internal sealed partial class GodotEngine : IDisposable
{
    private readonly twodog.Engine _engine;
    private readonly GodotInstance _instance;

    /// <summary>Starts the engine and opens the window.</summary>
    /// <param name="args">Additional Godot command line arguments.</param>
    public GodotEngine(string[] args)
    {
        if (OperatingSystem.IsWindows())
        {
            // Shader compilation can block the first start for several seconds. Godot's own main function does the same
            DisableProcessWindowsGhosting();
        }

        string contentDirectory = Path.Combine(AppContext.BaseDirectory, "Content");
        List<string> engineArgs = new List<string> { "--main-loop", "SceneTree", "--fullscreen" };
        engineArgs.AddRange(args);
        _engine = new twodog.Engine("Shamanlands", contentDirectory, engineArgs.ToArray());
        _instance = _engine.Start();
        Window = _engine.Tree.Root;
    }

    /// <summary>Gets the main window.</summary>
    public Window Window { get; }

    /// <summary>
    /// Processes input and renders a frame. Returns <see langword="false"/> when the application should exit.
    /// </summary>
    public bool RenderFrame()
    {
        return !_instance.Iteration();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _engine.Dispose();
    }

    [LibraryImport("user32")]
    private static partial void DisableProcessWindowsGhosting();
}
