using Godot;
using Shamanlands.Core;

namespace Shamanlands.View;

/// <summary>
/// Ground, sea, light and the starts of the tribes. The map wraps around, so it is laid out several times side by side
/// and seems to have no edge.
/// </summary>
internal sealed class Landscape
{
    // Bending moves the ground out of the place where Godot expects it
    private const float BendMargin = 800;

    // So far around the point one looks at there has to be land, otherwise the edge of the world comes into sight
    private const float Reach = 150;
    private const float ShadowDistance = 180;
    private const float PoleHeight = 2;
    private const float PoleWidth = 0.1f;

    private static readonly Color[] TribeColours =
    [
        new(0.15f, 0.35f, 0.95f), new(0.90f, 0.12f, 0.10f), new(0.95f, 0.85f, 0.10f), new(0.15f, 0.80f, 0.20f),
        new(0.10f, 0.80f, 0.85f), new(0.90f, 0.25f, 0.85f), new(0.95f, 0.55f, 0.10f), new(0.95f, 0.95f, 0.95f),
    ];

    private readonly Node3D _root = new();
    private readonly ShaderMaterial _ground = MaterialFrom("ground");
    private readonly ShaderMaterial _water = MaterialFrom("water");
    private readonly List<ShaderMaterial> _starts = [];

    // Holds everything that belongs to the current map
    private Node3D _map = new();

    /// <summary>Puts itself into the window, still without a map.</summary>
    public Landscape(Window window)
    {
        window.AddChild(_root);
        _root.AddChild(_map);
        AddLight();
    }

    /// <summary>Draws this world in place of the one before.</summary>
    public void Show(World world)
    {
        _map.QueueFree();
        _map = new Node3D();
        _root.AddChild(_map);
        _starts.Clear();
        int mapSize = world.Terrain.Grid.Size;
        _ground.SetShaderParameter("map_size", (float)mapSize);
        _water.SetShaderParameter("map_size", (float)mapSize);
        AddGround(world.Terrain);
        AddWater(mapSize);
        foreach (Cell start in world.Starts)
        {
            AddStart(world.Terrain, start);
        }
    }

    /// <summary>
    /// The land falls off in all directions from here, by <paramref name="bend"/> times the squared distance.
    /// </summary>
    public void BendAround(Vector3 middle, float bend)
    {
        foreach (ShaderMaterial material in _starts.Append(_ground).Append(_water))
        {
            material.SetShaderParameter("middle", middle);
            material.SetShaderParameter("bend", bend);
        }
    }

    private static ShaderMaterial MaterialFrom(string shader) =>
        new() { Shader = GD.Load<Shader>($"res://shaders/{shader}.gdshader") };

    private void AddLight()
    {
        _root.AddChild(new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-34, -50, 0),
            LightEnergy = 1.9f,
            ShadowEnabled = true,
            DirectionalShadowMaxDistance = ShadowDistance,
        });
        var colours = new ProceduralSkyMaterial
        {
            SkyTopColor = new Color(0.16f, 0.34f, 0.62f),
            SkyHorizonColor = new Color(0.62f, 0.74f, 0.84f),
            GroundHorizonColor = new Color(0.62f, 0.74f, 0.84f),
            GroundBottomColor = new Color(0.30f, 0.42f, 0.55f),
        };
        _root.AddChild(new WorldEnvironment
        {
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Sky,
                Sky = new Sky { SkyMaterial = colours },
                AmbientLightSource = Godot.Environment.AmbientSource.Sky,
                AmbientLightEnergy = 0.55f,
                TonemapMode = Godot.Environment.ToneMapper.Filmic,
            },
        });
    }

    private void AddGround(Terrain terrain)
    {
        int size = terrain.Grid.Size;
        var mesh = new GroundMesh(terrain, _ground);
        for (int y = 0; y < size; y += GroundMesh.PatchCells)
        {
            for (int x = 0; x < size; x += GroundMesh.PatchCells)
            {
                AddEverywhere(mesh.Patch(new Cell(x, y)), new Vector3(x, 0, y), size);
            }
        }
    }

    private void AddWater(int mapSize)
    {
        var plane = new PlaneMesh
        {
            Size = new Vector2(mapSize, mapSize),
            // Fine enough to bend with the ground
            SubdivideWidth = mapSize / 2 - 1,
            SubdivideDepth = mapSize / 2 - 1,
            Material = _water,
        };
        AddEverywhere(plane, new Vector3(mapSize / 2f, 0, mapSize / 2f), mapSize);
    }

    private void AddStart(Terrain terrain, Cell start)
    {
        ShaderMaterial material = MaterialFrom("marker");
        material.SetShaderParameter("colour", TribeColours[_starts.Count % TribeColours.Length]);
        _starts.Add(material);
        var pole = new CylinderMesh
        {
            Height = PoleHeight,
            TopRadius = PoleWidth,
            BottomRadius = PoleWidth,
            Material = material,
        };
        float ground = GroundMesh.HeightInView(terrain.Height(start));
        AddEverywhere(pole, new Vector3(start.X + 0.5f, ground + PoleHeight / 2, start.Y + 0.5f), terrain.Grid.Size);
    }

    private void AddEverywhere(Mesh mesh, Vector3 place, int mapSize)
    {
        int copies = (int)MathF.Ceiling(Reach / mapSize);
        for (int row = -copies; row <= copies; row++)
        {
            for (int column = -copies; column <= copies; column++)
            {
                _map.AddChild(new MeshInstance3D
                {
                    Mesh = mesh,
                    Position = place + new Vector3(column, 0, row) * mapSize,
                    ExtraCullMargin = BendMargin,
                });
            }
        }
    }
}
