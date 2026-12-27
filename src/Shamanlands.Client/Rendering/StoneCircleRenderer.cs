using Godot;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;

namespace Shamanlands.Client.Rendering;

/// <summary>Draws the stones of all stone circles and lets them rise from the ground at the start of a level.</summary>
internal sealed class StoneCircleRenderer
{
    // The signs exist in the colors of the four original tribes
    private const int TribeColorCount = 4;

    // Below the ground a stone starts with some distance to the surface
    private const float Clearance = 0.12f;

    private readonly World _world;
    private readonly TerrainShading _shading;
    private readonly TerrainSurface _surface;
    private readonly List<MultiMesh> _multiMeshes = new List<MultiMesh>();
    private readonly List<Cell> _changedCorners = new List<Cell>();
    private readonly float _stoneHeight;
    private double _lastTickTime = -1;

    /// <summary>Adds the scene nodes. The stones are hidden initially.</summary>
    public StoneCircleRenderer(
        Node3D parent, World world, TerrainShading shading, ObjectModelLoader modelLoader, ObjectMeshFactory meshFactory)
    {
        _world = world;
        _shading = shading;
        _surface = new TerrainSurface(world.Heightmap);
        foreach (StoneCircle circle in world.Map.Objects.StoneCircles)
        {
            ArrayMesh mesh = meshFactory.Create(modelLoader.Load(ObjectModelLoader.Stone, circle.Tribe % TribeColorCount));
            _stoneHeight = mesh.GetAabb().End.Y + Clearance;
            MultiMesh multiMesh = new MultiMesh
            {
                TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                Mesh = mesh,
            };
            multiMesh.InstanceCount = StoneCircle.StoneOffsets.Count;
            multiMesh.VisibleInstanceCount = 0;
            _multiMeshes.Add(multiMesh);
            WrappedInstances.Add(parent, multiMesh, world.Heightmap.Grid.Size);
        }
    }

    /// <summary>
    /// Updates the stones that rise. Returns the corners of the terrain on which they cast their shadows from now on.
    /// </summary>
    public IReadOnlyList<Cell> Update(double tickTime)
    {
        _changedCorners.Clear();
        int lastStoneTick = StoneCircle.StoneTicks[^1];
        if (_lastTickTime > lastStoneTick + StoneCircle.RisingTicks)
        {
            return _changedCorners;
        }

        IReadOnlyList<StoneCircle> circles = _world.Map.Objects.StoneCircles;
        for (int i = 0; i < circles.Count; i++)
        {
            UpdateCircle(circles[i], _multiMeshes[i], tickTime);
        }

        _lastTickTime = tickTime;
        return _changedCorners;
    }

    private void UpdateCircle(StoneCircle circle, MultiMesh multiMesh, double tickTime)
    {
        int visibleCount = 0;
        for (int i = 0; i < StoneCircle.StoneOffsets.Count; i++)
        {
            int startTick = StoneCircle.StoneTicks[i];
            if (tickTime < startTick)
            {
                break;
            }

            visibleCount++;
            Cell offset = StoneCircle.StoneOffsets[i];
            Cell cell = circle.Center + offset;
            if (_lastTickTime < startTick)
            {
                _shading.AddStone(cell);
                _changedCorners.Add(cell + new Cell(0, 1));
            }

            // The front of the model faces the center
            float angle = -Mathf.Atan2(offset.Y, offset.X) - Mathf.Pi / 2;
            float progress = Math.Min((float)(tickTime - startTick) / StoneCircle.RisingTicks, 1);
            Transform3D transform = _surface.GetTransform(cell, angle);
            multiMesh.SetInstanceTransform(i, transform.Translated(Vector3.Down * _stoneHeight * (1 - progress)));
        }

        multiMesh.VisibleInstanceCount = visibleCount;
    }
}
