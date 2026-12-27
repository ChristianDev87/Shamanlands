using Godot;
using Shamanlands.Core;
using Shamanlands.Original;
using Shamanlands.Session;

namespace Shamanlands.View;

/// <summary>
/// Everything visible. Drives the match and, until there is a menu, lets one leaf through the maps.
/// </summary>
public sealed class Game
{
    private const int SmallestSize = 128;
    private const int LargestSize = 512;
    private const int FewestTribes = 2;
    private const int MostTribes = 8;

    private const string Help =
        "1 bis 5: Zufallskarte     N / B: nächste / vorige     G: Größe     T: Stämme     M: Karten des Originals\n" +
        "Pfeile: bewegen und drehen, mit Strg seitlich     + / - oder Mausrad: Ansicht     Mausrand: schieben\n" +
        "O: Ordner des Originals     Esc: beenden";

    private readonly Window _window;
    private readonly Landscape _landscape;
    private readonly PlayerCamera _camera;
    private readonly Globe _globe;
    private readonly Caption _caption;

    private Installation? _installation = ChosenFolder.FindOriginal();
    private RandomMap _randomMap = new(Size: 256, Tribes: 4, Number: 1, MapKind.HillCountry);

    // The mission on the screen, 0 for a random map
    private int _mission;
    private Match? _match;

    /// <summary>Fills the window with the first map.</summary>
    public Game(Window window)
    {
        _window = window;
        _window.Msaa3D = Viewport.Msaa.Msaa4X;
        _landscape = new Landscape(window);
        _camera = new PlayerCamera(window);
        _globe = new Globe(window);
        _caption = new Caption(window);
        _window.WindowInput += OnInput;
        BeginWithOriginal();
        Advance(TimeSpan.Zero);
    }

    /// <summary>Time has passed since the last picture.</summary>
    public void Advance(TimeSpan time)
    {
        _match?.PassTime(time);
        _camera.Fly((float)time.TotalSeconds);
        _landscape.BendAround(_camera.Target, _camera.Bend);
        _globe.TurnTo(_camera.Target, _camera.GlobeShare);
    }

    private void OnInput(InputEvent input)
    {
        if (input is InputEventKey { Pressed: true, Echo: false } key)
        {
            OnKey(key.Keycode);
        }

        _camera.OnInput(input);
    }

    private void OnKey(Key key)
    {
        switch (key)
        {
            case Key.Escape:
                _window.GetTree().Quit();
                break;
            case Key.O:
                AskForFolder();
                break;
            case Key.M:
                BeginMission(Math.Max(_mission, 1));
                break;
            case Key.N when _mission > 0:
                BeginMission(_mission % Mission.Count + 1);
                break;
            case Key.B when _mission > 0:
                BeginMission(_mission == 1 ? Mission.Count : _mission - 1);
                break;
            default:
                if (OtherRandomMap(key) is { } map)
                {
                    BeginRandomMap(map);
                }

                break;
        }
    }

    private RandomMap? OtherRandomMap(Key key) => key switch
    {
        >= Key.Key1 and <= Key.Key5 => _randomMap with { Kind = (MapKind)(key - Key.Key1) },
        Key.N => _randomMap with { Number = _randomMap.Number + 1 },
        Key.B => _randomMap with { Number = Math.Max(_randomMap.Number - 1, 1) },
        Key.G => _randomMap with { Size = _randomMap.Size == LargestSize ? SmallestSize : _randomMap.Size * 2 },
        Key.T => _randomMap with { Tribes = _randomMap.Tribes == MostTribes ? FewestTribes : _randomMap.Tribes + 1 },
        _ => null,
    };

    private void BeginWithOriginal()
    {
        if (_installation is null)
        {
            BeginRandomMap(_randomMap);
            return;
        }

        try
        {
            _camera.UseLevels(ViewLevel.ReadAll(_installation.Read("data/VCONFIG0.DAT")));
        }
        catch (OriginalFileException)
        {
            // The camera has levels of its own for this case
        }

        BeginMission(1);
    }

    private void BeginRandomMap(RandomMap map)
    {
        _mission = 0;
        _randomMap = map;
        MapLayout layout = map.Create();
        string kind = map.Kind switch
        {
            MapKind.HillCountry => "Hügelland",
            MapKind.Islands => "Inseln",
            MapKind.Mountains => "Gebirge",
            MapKind.Lakeland => "Seenland",
            _ => "Ringmeer",
        };
        string title = $"{kind} Nr. {map.Number}, {map.Size} x {map.Size} Felder, {map.Tribes} Stämme";
        Begin(new Mission(layout, CameraStart.AtFirstTribe(layout)), map.Number, title);
    }

    private void BeginMission(int number)
    {
        if (_installation is null)
        {
            return;
        }

        try
        {
            Begin(Mission.Load(_installation, number), (ulong)number, $"Original, Karte {number}");
            _mission = number;
        }
        catch (OriginalFileException problem)
        {
            _caption.Show(problem.Message);
        }
    }

    private void Begin(Mission mission, ulong seed, string title)
    {
        _match = new Match(mission.Map, seed);
        _landscape.Show(_match.World);
        _globe.Show(_match.World.Terrain);
        _camera.BeginAt(mission.Camera, _match.World.Terrain.Grid.Size);
        string hint = _installation is null
            ? "\nPopulous: The Beginning wurde nicht gefunden. O: den Ordner auswählen, in dem es liegt"
            : "";
        _caption.Show($"{title}\n{Help}{hint}");
    }

    private void AskForFolder()
    {
        DisplayServer.FileDialogShow("Ordner von Populous: The Beginning auswählen", "", "", showHidden: false,
            DisplayServer.FileDialogMode.OpenDir, [], Callable.From<bool, string[], int>(TakeFolder));
    }

    private void TakeFolder(bool isChosen, string[] folders, int filter)
    {
        if (!isChosen || folders.Length == 0)
        {
            return;
        }

        if (ChosenFolder.Choose(folders[0]) is { } chosen)
        {
            _installation = chosen;
            BeginWithOriginal();
            return;
        }

        _caption.Show($"In diesem Ordner ist Populous: The Beginning nicht: {folders[0]}\nO: anderen Ordner auswählen");
    }
}
