using Godot;
using Shamanlands.Assets.Sprites;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the scene nodes of everything that is drawn as a flat image: people and plants.</summary>
internal sealed class SpriteRenderer
{
    // Size of an image in cells, measured in the original
    private const float ImageSize = 1.27f;

    // Sprites of grass and cattail in the original
    private const int FirstPlantSprite = 2;

    // Neighbors do not move in lockstep
    private const int PhaseStep = 7;
    private const int PhaseCount = 60;

    private readonly Window _window;
    private readonly TerrainMaterials _materials;
    private Node3D? _spritesNode;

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
        }
    }

    /// <summary>Replaces the displayed people and plants.</summary>
    public void SetObjects(GameMap map, SpriteLoader loader)
    {
        Clear();
        _spritesNode = new Node3D();
        _window.AddChild(_spritesNode);

        TerrainSurface surface = new TerrainSurface(map.Heightmap);
        AddPeople(_spritesNode, map, loader, surface);
        AddPlants(_spritesNode, map, loader, surface);
    }

    private void AddPeople(Node3D parent, GameMap map, SpriteLoader loader, TerrainSurface surface)
    {
        SpriteAtlasBuilder atlas = new SpriteAtlasBuilder(loader);
        PersonAnimationSet animations = new PersonAnimationSet(loader, atlas);
        List<Transform3D> transforms = new List<Transform3D>();
        List<Color> customData = new List<Color>();
        foreach (Person person in map.Objects.People)
        {
            float x = (float)person.X / Heightmap.UnitsPerCell;
            float z = (float)person.Y / Heightmap.UnitsPerCell;
            Vector3 position = new Vector3(x, surface.GetHeight(x, z), z);

            // The z axis of the instance is the viewing direction. Heading 0 is north, which is -z
            float angle = Mathf.Pi - person.Heading * Mathf.Tau / Person.HeadingUnitsPerTurn;
            transforms.Add(new Transform3D(new Basis(Vector3.Up, angle), position));

            PersonAnimation animation = animations.GetStanding(person);
            int phase = customData.Count * PhaseStep % PhaseCount;
            customData.Add(new Color(animation.FirstCell, animation.FrameCount, animation.TicksPerFrame, phase));
        }

        if (transforms.Count == 0)
        {
            return;
        }

        ImageTexture texture = atlas.Build();
        int mapSize = map.Heightmap.Grid.Size;
        QuadMesh shadows = CreateMesh("sprite_shadow", texture, isDirectional: true);
        WrappedInstances.Add(parent, shadows, transforms, customData, mapSize);
        QuadMesh mesh = CreateMesh("sprite", texture, isDirectional: true);
        WrappedInstances.Add(parent, mesh, transforms, customData, mapSize);
    }

    private void AddPlants(Node3D parent, GameMap map, SpriteLoader loader, TerrainSurface surface)
    {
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
            QuadMesh mesh = CreateMesh("sprite", atlas.Build(), isDirectional: false);
            WrappedInstances.Add(parent, mesh, transforms, customData, map.Heightmap.Grid.Size);
        }
    }

    private QuadMesh CreateMesh(string shaderName, ImageTexture atlas, bool isDirectional)
    {
        ShaderMaterial material = _materials.CreateObjectMaterial(shaderName);
        material.SetShaderParameter("atlas", atlas);
        material.SetShaderParameter("columns", SpriteAtlasBuilder.Columns);
        material.SetShaderParameter("is_directional", isDirectional);

        // The feet are at the origin
        float footOffset = (float)PersonAnimationParser.FootY / PersonAnimationParser.ImageSize - 0.5f;
        return new QuadMesh
        {
            Size = new Vector2(ImageSize, ImageSize),
            CenterOffset = new Vector3(0, footOffset * ImageSize, 0),
            Material = material,
        };
    }
}
