using Godot;
using Shamanlands.Assets;
using Shamanlands.Assets.Cameras;
using Shamanlands.Assets.Models;
using Shamanlands.Assets.Sprites;
using Shamanlands.Assets.Themes;
using Shamanlands.Client.Assets;
using Shamanlands.Client.Cameras;
using Shamanlands.Client.Controls;
using Shamanlands.Client.Rendering;
using Shamanlands.Client.UserInterface;
using Shamanlands.Game;

namespace Shamanlands.Client;

/// <summary>Connects the game session with rendering, camera and user interface.</summary>
public sealed class GameClient
{
    private const string CameraConfigurationFile = "data/VCONFIG0.DAT";

    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private readonly TerrainRenderer _terrainRenderer;
    private readonly ObjectRenderer _objectRenderer;
    private readonly SpriteRenderer _spriteRenderer;
    private readonly SkyRenderer _skyRenderer;
    private readonly GlobeRenderer _globeRenderer;
    private readonly CameraController _camera;
    private readonly GameCursor _cursor = new GameCursor();
    private readonly SelectionController _selectionController;
    private readonly StatusOverlay _statusOverlay;
    private readonly InstallationDialog _installationDialog;
    private readonly CloudMotion _clouds = new CloudMotion();
    private readonly LevelSelection _levelSelection = new LevelSelection();

    private GameInstallation? _installation;
    private GameSession? _session;

    /// <summary>Creates the scene and starts the first level.</summary>
    public GameClient(Window window)
    {
        _window = window;
        _window.Msaa3D = Viewport.Msaa.Msaa4X;
        _materials = new TerrainMaterials();
        _terrainRenderer = new TerrainRenderer(window, _materials);
        _objectRenderer = new ObjectRenderer(window, _materials);
        _spriteRenderer = new SpriteRenderer(window, _materials);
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
            _materials.SetTickTime(_session.TickTime);
            _spriteRenderer.Update((float)_session.TickProgress);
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
        _materials.SetMap(level.Map);
        _materials.SetTheme(theme);
        _skyRenderer.SetTextures(theme.Sky);
        _terrainRenderer.SetMap(level.Map);
        ShowObjects(level, _session);
        _selectionController.SetSession(_session, new WorldProjection(_camera, level.Map.Heightmap));
        _camera.SetPose(level.StartCamera, level.Map.Heightmap.Grid.Size);
        _clouds.Reset();
    }

    private void ShowObjects(Level level, GameSession session)
    {
        if (_installation is null)
        {
            _objectRenderer.Clear();
            _spriteRenderer.Clear();
            _cursor.Clear();
            return;
        }

        ModelTexture texture = new ModelTextureLoader(_installation).Load(level.ThemeIndex);
        ObjectModelLoader modelLoader = new ObjectModelLoader(_installation, level.ModelBankIndex);
        _objectRenderer.SetObjects(level.Map, modelLoader, texture);
        SpriteLoader spriteLoader = new SpriteLoader(_installation, level.ThemeIndex);
        _spriteRenderer.SetSession(session, spriteLoader);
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
