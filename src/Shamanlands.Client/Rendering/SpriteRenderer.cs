using Godot;
using Shamanlands.Assets.Sprites;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the scene nodes of everything that is drawn as a flat image: people and plants.</summary>
internal sealed class SpriteRenderer
{
    // Sprites of grass and cattail in the original
    private const int FirstPlantSprite = 2;

    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private Node3D? _spritesNode;
    private PersonRenderer? _personRenderer;

    /// <summary>Initializes the renderer.</summary>
    public SpriteRenderer(Window window, TerrainMaterials materials)
    {
        _window = window;
        _materials = materials;
    }

    /// <summary>Removes all sprites.</summary>
    public void Clear()
    {
        if (_spritesNode is not null)
        {
            _spritesNode.QueueFree();
            _spritesNode = null;
            _personRenderer = null;
        }
    }

    /// <summary>Replaces the displayed people and plants.</summary>
    public void SetWorld(World world, SpriteLoader loader)
    {
        Clear();
        _spritesNode = new Node3D();
        _window.AddChild(_spritesNode);

        _personRenderer = new PersonRenderer(_spritesNode, _materials, loader, world.People, world.Map.Heightmap);
        AddPlants(_spritesNode, world.Map, loader);
    }

    /// <summary>Updates the people.</summary>
    /// <param name="alpha">Progress from the last tick to the next one, from 0 to 1.</param>
    public void Update(float alpha)
    {
        if (_personRenderer is not null)
        {
            _personRenderer.Update(alpha);
        }
    }

    private void AddPlants(Node3D parent, GameMap map, SpriteLoader loader)
    {
        TerrainSurface surface = new TerrainSurface(map.Heightmap);
        SpriteAtlasBuilder atlas = new SpriteAtlasBuilder(loader);
        Dictionary<int, int> cells = new Dictionary<int, int>();
        List<Transform3D> transforms = new List<Transform3D>();
        List<Color> customData = new List<Color>();
        foreach (Plant plant in map.Objects.Plants)
        {
            if (!cells.TryGetValue(plant.Species, out int cell))
            {
                cell = atlas.AddStandingSprite(loader.LoadEffectSprite(FirstPlantSprite + plant.Species));
                cells.Add(plant.Species, cell);
            }

            float x = plant.Cell.X + 0.5f;
            float z = plant.Cell.Y + 0.5f;
            transforms.Add(new Transform3D(Basis.Identity, new Vector3(x, surface.GetHeight(x, z), z)));
            customData.Add(new Color(cell, 1, 1, 0));
        }

        if (transforms.Count > 0)
        {
            ArrayMesh mesh = new ArrayMesh();
            SpriteMeshFactory.AddSurface(mesh, _materials, "sprite", atlas.Build(), isDirectional: false);
            WrappedInstances.Add(parent, mesh, transforms, customData, map.Heightmap.Grid.Size);
        }
    }
}
