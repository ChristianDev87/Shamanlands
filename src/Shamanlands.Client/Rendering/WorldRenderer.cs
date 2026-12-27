using Godot;
using Shamanlands.Assets;
using Shamanlands.Assets.Models;
using Shamanlands.Assets.Sprites;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;

namespace Shamanlands.Client.Rendering;

/// <summary>Draws the world of a running game: terrain, objects, people and effects.</summary>
internal sealed class WorldRenderer
{
    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private readonly TerrainRenderer _terrainRenderer;
    private readonly ObjectRenderer _objectRenderer;
    private readonly SpriteRenderer _spriteRenderer;

    private GameSession? _session;
    private TerrainChangeDetector? _changeDetector;
    private TerrainShading? _shading;
    private TerrainTextures? _textures;
    private Node3D? _effectsNode;
    private StoneCircleRenderer? _stoneCircleRenderer;
    private ParticleRenderer? _particleRenderer;
    private SummoningEffects? _summoningEffects;

    /// <summary>Initializes the renderer.</summary>
    public WorldRenderer(Window window, TerrainMaterials materials)
    {
        _window = window;
        _materials = materials;
        _terrainRenderer = new TerrainRenderer(window, materials);
        _objectRenderer = new ObjectRenderer(window);
        _spriteRenderer = new SpriteRenderer(window, materials);
    }

    /// <summary>Replaces the displayed world by its terrain. Everything else follows with <see cref="ShowObjects"/>.</summary>
    public void SetSession(GameSession session)
    {
        Clear();
        World world = session.World;
        _session = session;
        _shading = new TerrainShading(world.Heightmap, world.Map.Objects);
        _textures = new TerrainTextures(world.Heightmap, _shading);
        _changeDetector = new TerrainChangeDetector(world.Heightmap);
        _materials.SetMap(_textures, world.Heightmap.Grid.Size);
        _terrainRenderer.SetTerrain(world.Heightmap);
    }

    /// <summary>Shows the objects and people with the images of the original game.</summary>
    /// <exception cref="AssetException">A file is missing or invalid.</exception>
    public void ShowObjects(GameInstallation installation, Level level, SpriteLoader spriteLoader)
    {
        if (_session is null || _shading is null)
        {
            return;
        }

        World world = _session.World;
        ModelTexture texture = new ModelTextureLoader(installation).Load(level.ThemeIndex);
        ObjectModelLoader modelLoader = new ObjectModelLoader(installation, level.ModelBankIndex);
        ObjectMeshFactory meshFactory = new ObjectMeshFactory(_materials, texture);
        _objectRenderer.SetWorld(world, modelLoader, meshFactory);
        _spriteRenderer.SetSession(_session, spriteLoader);

        _effectsNode = new Node3D();
        _window.AddChild(_effectsNode);
        _stoneCircleRenderer = new StoneCircleRenderer(_effectsNode, world, _shading, modelLoader, meshFactory);
        EffectAtlas atlas = new EffectAtlas(new EffectSpriteLoader(installation, level.ThemeIndex));
        _particleRenderer = new ParticleRenderer(_effectsNode, _materials, atlas, world.Heightmap.Grid.Size);
        _summoningEffects = new SummoningEffects(_particleRenderer, world);
    }

    /// <summary>Follows the changes of the simulation.</summary>
    public void Update()
    {
        if (_session is null || _changeDetector is null || _textures is null)
        {
            return;
        }

        double tickTime = _session.TickTime;
        _materials.SetTickTime(tickTime);
        IReadOnlyList<Cell> changes = _changeDetector.FindChanges();
        if (changes.Count > 0)
        {
            _terrainRenderer.Update(changes);
            _textures.Update(changes);
            _objectRenderer.UpdateGround();
        }

        _spriteRenderer.Update((float)_session.TickProgress);
        if (_stoneCircleRenderer is null || _particleRenderer is null || _summoningEffects is null)
        {
            return;
        }

        _textures.Update(_stoneCircleRenderer.Update(tickTime));
        _summoningEffects.Update(tickTime);
        foreach (WorldEvent worldEvent in _session.Events)
        {
            if (worldEvent.Type == WorldEventType.WildmanConverted)
            {
                _summoningEffects.AddConversion(worldEvent, tickTime);
            }
        }

        _particleRenderer.Update(tickTime);
    }

    private void Clear()
    {
        _objectRenderer.Clear();
        _spriteRenderer.Clear();
        _stoneCircleRenderer = null;
        _particleRenderer = null;
        _summoningEffects = null;
        if (_effectsNode is not null)
        {
            _effectsNode.QueueFree();
            _effectsNode = null;
        }
    }
}
