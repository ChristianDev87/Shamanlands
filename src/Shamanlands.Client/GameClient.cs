using Godot;
using Shamanlands.Assets;
using Shamanlands.Assets.Cameras;
using Shamanlands.Assets.Sprites;
using Shamanlands.Assets.Themes;
using Shamanlands.Client.Assets;
using Shamanlands.Client.Audio;
using Shamanlands.Client.Cameras;
using Shamanlands.Client.Controls;
using Shamanlands.Client.Rendering;
using Shamanlands.Client.UserInterface;
using Shamanlands.Core.Simulation;
using Shamanlands.Game;

namespace Shamanlands.Client;

/// <summary>Connects the game session with rendering, camera and user interface.</summary>
public sealed class GameClient
{
    private const string CameraConfigurationFile = "data/VCONFIG0.DAT";

    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private readonly WorldRenderer _worldRenderer;
    private readonly SkyRenderer _skyRenderer;
    private readonly GlobeRenderer _globeRenderer;
    private readonly CameraController _camera;
    private readonly SoundPlayer _soundPlayer;
    private readonly GameCursor _cursor = new GameCursor();
    private readonly SelectionController _selectionController;
    private readonly StatusOverlay _statusOverlay;
    private readonly InstallationDialog _installationDialog;
    private readonly CloudMotion _clouds = new CloudMotion();
    private readonly LevelSelection _levelSelection = new LevelSelection();

    private GameInstallation? _installation;
    private GameSession? _session;
    private WorldProjection? _projection;

    /// <summary>Creates the scene and starts the first level.</summary>
    public GameClient(Window window)
    {
        _window = window;
        _window.Msaa3D = Viewport.Msaa.Msaa4X;
        _materials = new TerrainMaterials();
        _worldRenderer = new WorldRenderer(window, _materials);
        _soundPlayer = new SoundPlayer(window);
        _skyRenderer = new SkyRenderer(window);
        _camera = new CameraController(window);
        _globeRenderer = new GlobeRenderer(window, _materials);
        _selectionController = new SelectionController(window, _camera, new GroundAreaRenderer(_materials), _cursor);
        _statusOverlay = new StatusOverlay(window);
        _installationDialog = new InstallationDialog(window);
        _installationDialog.InstallationSelected += OnInstallationSelected;
        _window.WindowInput += OnWindowInput;

        UseInstallation(InstallationSettings.LoadInstallation());
        if (_installation is null)
        {
            _installationDialog.Show(GameInstallationLocator.Find());
        }

        Update(TimeSpan.Zero);
    }

    /// <summary>Updates simulation and rendering by the time of a frame.</summary>
    public void Update(TimeSpan frameTime)
    {
        if (_session is not null)
        {
            _session.Update(frameTime);
            _worldRenderer.Update();
            PlaySounds(_session);
        }

        float deltaTime = (float)frameTime.TotalSeconds;
        _camera.IsEdgeScrollingEnabled = !_selectionController.IsDragging;
        _camera.Update(deltaTime);
        _selectionController.IsEnabled = _camera.GlobeTransition == 0 && !_installationDialog.IsOpen;
        _selectionController.Update(frameTime);
        _materials.SetCamera(_camera.Target, _camera.Curvature, _camera.HorizonDistance);

        Vector2I windowSize = _window.Size;
        float aspectRatio = (float)windowSize.X / windowSize.Y;
        _skyRenderer.SetView(aspectRatio, _camera.HorizonPosition);
        _clouds.Update(deltaTime, _camera.Heading, _camera.LastMovement);
        _skyRenderer.SetClouds(_clouds);
        _globeRenderer.SetTransition(_camera.GlobeTransition);
    }

    private void OnWindowInput(InputEvent inputEvent)
    {
        if (_installationDialog.IsOpen)
        {
            return;
        }

        _camera.HandleInput(inputEvent);
        _selectionController.HandleInput(inputEvent);
        if (inputEvent is not InputEventKey { Pressed: true, Echo: false } keyEvent)
        {
            return;
        }

        if (keyEvent.Keycode == Key.Escape)
        {
            _window.GetTree().Quit();
        }
        else if (keyEvent.Keycode == Key.O)
        {
            _installationDialog.SelectDirectory();
        }
        else if (_levelSelection.HandleKey(keyEvent.Keycode))
        {
            StartSelectedLevel();
        }
    }

    private void UseInstallation(GameInstallation? installation)
    {
        _installation = installation;
        _levelSelection.IsCampaignAvailable = installation is not null;
        if (installation is not null)
        {
            LoadCameraPresets(installation);
            LoadSounds(installation);
        }

        StartSelectedLevel();
    }

    private void LoadCameraPresets(GameInstallation installation)
    {
        try
        {
            _camera.SetPresets(CameraPresetParser.Parse(installation.ReadFile(CameraConfigurationFile)));
        }
        catch (AssetException exception)
        {
            GD.PushWarning($"Using the default camera. {exception.Message}");
        }
    }

    private void LoadSounds(GameInstallation installation)
    {
        try
        {
            _soundPlayer.Load(installation);
        }
        catch (AssetException exception)
        {
            GD.PushWarning($"Playing without sounds. {exception.Message}");
        }
    }

    private void PlaySounds(GameSession session)
    {
        if (_projection is null)
        {
            return;
        }

        foreach (WorldEvent worldEvent in session.Events)
        {
            _soundPlayer.Play(worldEvent, _projection);
        }
    }

    private void StartSelectedLevel()
    {
        try
        {
            StartLevel(_levelSelection.CreateLevel(_installation));
            _statusOverlay.ShowLevel(_levelSelection.Title, _installation is not null);
        }
        catch (AssetException exception)
        {
            GD.PushError(exception.Message);
            _statusOverlay.ShowError($"Eine Datei des Originals fehlt oder ist beschädigt: {exception.FileName}");
        }
    }

    private void StartLevel(Level level)
    {
        TerrainTheme theme = LoadTheme(level.ThemeIndex);
        _session = new GameSession(level.Map, level.Seed);
        _projection = new WorldProjection(_camera, _session.World.Heightmap);
        _worldRenderer.SetSession(_session);
        _materials.SetTheme(theme);
        _skyRenderer.SetTextures(theme.Sky);
        ShowObjects(level);
        _selectionController.SetSession(_session, _projection);
        _camera.SetPose(level.StartCamera, level.Map.Heightmap.Grid.Size);
        _clouds.Reset();
    }

    private void ShowObjects(Level level)
    {
        if (_installation is null)
        {
            _cursor.Clear();
            return;
        }

        SpriteLoader spriteLoader = new SpriteLoader(_installation, level.ThemeIndex);
        _worldRenderer.ShowObjects(_installation, level, spriteLoader);
        _cursor.Load(spriteLoader, _window.Size.Y);
    }

    private TerrainTheme LoadTheme(int index)
    {
        if (_installation is null)
        {
            return FallbackThemeFactory.Create();
        }

        TerrainThemeLoader loader = new TerrainThemeLoader(_installation);
        return loader.Load(index);
    }

    private void OnInstallationSelected(GameInstallation installation)
    {
        InstallationSettings.SaveInstallation(installation);
        UseInstallation(installation);
    }
}
