using Godot;
using Shamanlands.Assets.Models;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;
using Tree = Shamanlands.Core.Scenery.Tree;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the scene nodes of buildings and trees.</summary>
internal sealed class ObjectRenderer
{
    // Points up to this height above the lowest point belong to the foot of a tree
    private const float FootHeight = 0.06f;

    private readonly Window _window;
    private readonly Dictionary<int, (MultiMesh MultiMesh, Model Model)> _groups = new Dictionary<int, (MultiMesh MultiMesh, Model Model)>();
    private Node3D? _objectsNode;
    private World? _world;

    /// <summary>Initializes the renderer.</summary>
    public ObjectRenderer(Window window)
    {
        _window = window;
    }

    /// <summary>Removes all objects.</summary>
    public void Clear()
    {
        if (_objectsNode is not null)
        {
            _objectsNode.QueueFree();
            _objectsNode = null;
            _world = null;
            _groups.Clear();
        }
    }

    /// <summary>Replaces the displayed objects.</summary>
    public void SetWorld(World world, ObjectModelLoader modelLoader, ObjectMeshFactory meshFactory)
    {
        Clear();
        _world = world;
        _objectsNode = new Node3D();
        _window.AddChild(_objectsNode);
        foreach ((int index, List<Transform3D> transforms) in FindTransforms(world))
        {
            Model model = modelLoader.Load(index, tribe: 0);
            LowerTrees(index, transforms, model, world.Heightmap);
            MultiMesh multiMesh = WrappedInstances.CreateMultiMesh(meshFactory.Create(model), transforms, customData: null);
            WrappedInstances.Add(_objectsNode, multiMesh, world.Heightmap.Grid.Size);
            _groups.Add(index, (multiMesh, model));
        }
    }

    /// <summary>Moves all objects to the ground after the terrain has changed.</summary>
    public void UpdateGround()
    {
        if (_world is null)
        {
            return;
        }

        foreach ((int index, List<Transform3D> transforms) in FindTransforms(_world))
        {
            (MultiMesh multiMesh, Model model) = _groups[index];
            LowerTrees(index, transforms, model, _world.Heightmap);
            for (int i = 0; i < transforms.Count; i++)
            {
                multiMesh.SetInstanceTransform(i, transforms[i]);
            }
        }
    }

    /// <summary>Returns the transforms of all objects, grouped by model.</summary>
    private static Dictionary<int, List<Transform3D>> FindTransforms(World world)
    {
        Dictionary<int, List<Transform3D>> groups = new Dictionary<int, List<Transform3D>>();
        foreach (Building building in world.Map.Objects.Buildings)
        {
            Transform3D transform = GetTransform(building.Placement, world.Heightmap);
            AddTransform(groups, ObjectModelLoader.GetModelIndex(building), transform);
        }

        TerrainSurface surface = new TerrainSurface(world.Heightmap);
        foreach (Tree tree in world.Map.Objects.Trees)
        {
            Transform3D transform = surface.GetTransform(tree.Cell, tree.Rotation * Mathf.Pi / 2);
            AddTransform(groups, ObjectModelLoader.GetModelIndex(tree), transform);
        }

        return groups;
    }

    private static void AddTransform(
        Dictionary<int, List<Transform3D>> groups, int modelIndex, Transform3D transform)
    {
        if (!groups.TryGetValue(modelIndex, out List<Transform3D>? transforms))
        {
            transforms = new List<Transform3D>();
            groups.Add(modelIndex, transforms);
        }

        transforms.Add(transform);
    }

    private static Transform3D GetTransform(BuildingPlacement placement, Heightmap heightmap)
    {
        Vector3 position = new Vector3(placement.X, GetGroundHeight(placement, heightmap), placement.Y);
        Basis basis = new Basis(Vector3.Up, placement.Rotation * Mathf.Pi / 2);
        return new Transform3D(basis, position / Heightmap.UnitsPerCell);
    }

    /// <summary>
    /// Lowers trees until no part of their foot is above the ground. Some trunks are slanted, so that the foot is not in
    /// the center of the cell.
    /// </summary>
    private static void LowerTrees(int modelIndex, List<Transform3D> transforms, Model model, Heightmap heightmap)
    {
        if (!ObjectModelLoader.IsTree(modelIndex))
        {
            return;
        }

        TerrainSurface surface = new TerrainSurface(heightmap);
        List<Vector3> foot = FindFoot(model);
        for (int i = 0; i < transforms.Count; i++)
        {
            Transform3D transform = transforms[i];
            float gap = 0;
            foreach (Vector3 point in foot)
            {
                Vector3 position = transform * point;
                gap = Math.Max(gap, position.Y - surface.GetHeight(position.X, position.Z));
            }

            transforms[i] = new Transform3D(transform.Basis, transform.Origin + Vector3.Down * gap);
        }
    }

    private static List<Vector3> FindFoot(Model model)
    {
        List<Vector3> points = new List<Vector3>();
        float lowest = float.MaxValue;
        foreach (System.Numerics.Vector3 position in model.Opaque.Positions.Concat(model.Cutout.Positions))
        {
            points.Add(new Vector3(position.X, position.Y, position.Z));
            lowest = Math.Min(lowest, position.Y);
        }

        List<Vector3> foot = new List<Vector3>();
        foreach (Vector3 point in points)
        {
            if (point.Y < lowest + FootHeight)
            {
                foot.Add(point);
            }
        }

        return foot;
    }

    /// <summary>Returns the highest corner below the building. The original levels are flat there.</summary>
    private static int GetGroundHeight(BuildingPlacement placement, Heightmap heightmap)
    {
        int height = 0;
        foreach (Cell cell in placement.Cells)
        {
            height = Math.Max(height, heightmap.GetHeight(cell));
            height = Math.Max(height, heightmap.GetHeight(cell + new Cell(1, 0)));
            height = Math.Max(height, heightmap.GetHeight(cell + new Cell(0, 1)));
            height = Math.Max(height, heightmap.GetHeight(cell + new Cell(1, 1)));
        }

        return height;
    }
}
