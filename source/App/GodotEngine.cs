using System.Runtime.InteropServices;
using Godot;

namespace Shamanlands.App;

/// <summary>
/// Godot, running inside this program. There can only be one. This is the only place that knows 2dog, the package that
/// makes Godot a library: whoever wants to replace it only has to change this class.
/// </summary>
internal sealed partial class GodotEngine : IDisposable
{
    private readonly twodog.Engine _engine;
    private readonly GodotInstance _godot;

    /// <summary>
    /// Opens the window, borderless on the whole main monitor. The arguments are those of the program, Godot understands
    /// its usual ones.
    /// </summary>
    public GodotEngine(string[] arguments)
    {
        if (OperatingSystem.IsWindows())
        {
            // The first start takes a while, because the graphics driver prepares everything. Windows must not declare
            // the window dead meanwhile. Godot does the same in its own program, which is not used here
            DisableProcessWindowsGhosting();
        }

        string data = Path.Combine(AppContext.BaseDirectory, "data");
        // Everything visible is built by this project, so Godot begins with an empty window instead of a scene file
        _engine = new twodog.Engine("Shamanlands", data, ["--main-loop", "SceneTree", "--fullscreen", .. arguments]);
        _godot = _engine.Start();
        Window = _engine.Tree.Root;
    }

    /// <summary>The window, still empty.</summary>
    public Window Window { get; }

    /// <summary>Handles mouse and keyboard and draws. False once the player has closed the game.</summary>
    public bool ShowNextPicture() => !_godot.Iteration();

    /// <summary>Closes the window and cleans up.</summary>
    public void Dispose()
    {
        _engine.Dispose();
    }

    [LibraryImport("user32")]
    private static partial void DisableProcessWindowsGhosting();
}
