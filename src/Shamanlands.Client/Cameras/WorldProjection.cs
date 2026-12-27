using Godot;
using Shamanlands.Client.Rendering;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Cameras;

/// <summary>Converts between positions on the screen and on the curved map.</summary>
internal sealed class WorldProjection
{
    // Distances along a ray in cells
    private const float StepLength = 0.25f;
    private const float FineStepLength = 0.05f;
    private const float MaxRayLength = 160;
    private const int RefinementCount = 12;

    // The ground directly around a point does not hide it
    private const float Clearance = 0.4f;

    private readonly CameraController _camera;
    private readonly TerrainSurface _surface;
    private readonly int _mapSize;

    /// <summary>Initializes the projection for a map.</summary>
    public WorldProjection(CameraController camera, Heightmap heightmap)
    {
        _camera = camera;
        _surface = new TerrainSurface(heightmap);
        _mapSize = heightmap.Grid.Size;
    }

    /// <summary>
    /// Returns the position on the map in cells below a point of the screen, or <see langword="null"/> for the sky.
    /// </summary>
    public Vector2? FindGround(Vector2 screenPosition)
    {
        Vector3 origin = _camera.Camera.GlobalPosition;
        Vector3 direction = GetRayDirection(screenPosition);
        float start = 0;
        for (float end = StepLength; end < MaxRayLength; end += StepLength)
        {
            if (IsBelowGround(origin + direction * end))
            {
                Vector3 point = origin + direction * RefineIntersection(origin, direction, start, end);
                return GetVisiblePosition(point);
            }

            start = end;
        }

        return null;
    }

    /// <summary>
    /// Returns where a point above the ground is on the screen, or <see langword="null"/> if it is too far away or
    /// behind the camera.
    /// </summary>
    /// <param name="mapPosition">Position on the map in cells.</param>
    /// <param name="height">Height above the ground in cells.</param>
    public ScreenPoint? Project(Vector2 mapPosition, float height)
    {
        Vector3 point = GetPoint(mapPosition, height);
        if (GetDistanceToTarget(point) > DrawDistance.Maximum)
        {
            return null;
        }

        Vector3 local = _camera.Camera.GlobalTransform.AffineInverse() * point;
        float depth = -local.Z;
        if (depth < _camera.Camera.Near)
        {
            return null;
        }

        Projection projection = _camera.Camera.GetCameraProjection();
        float x = (projection.X.X * local.X + projection.Z.X * local.Z) / depth;
        float y = (projection.Y.Y * local.Y + projection.Z.Y * local.Z) / depth;
        Vector2 size = GetScreenSize();
        Vector2 position = new Vector2((x + 1) / 2, (1 - y) / 2) * size;
        return new ScreenPoint(position, projection.Y.Y / depth * size.Y / 2);
    }

    /// <summary>Returns the distance between a position on the map and the camera target in cells.</summary>
    public float GetDistanceToTarget(Vector2 mapPosition)
    {
        return GetDistanceToTarget(GetPoint(mapPosition, height: 0));
    }

    /// <summary>Returns whether no hill hides a point above the ground.</summary>
    public bool IsVisible(Vector2 mapPosition, float height)
    {
        Vector3 point = GetPoint(mapPosition, height);
        Vector3 toCamera = _camera.Camera.GlobalPosition - point;
        float distance = toCamera.Length();
        Vector3 direction = toCamera / distance;
        for (float position = Clearance; position < distance; position += FineStepLength)
        {
            if (IsBelowGround(point + direction * position))
            {
                return false;
            }
        }

        return true;
    }

    private Vector2 GetScreenSize()
    {
        return _camera.Camera.GetViewport().GetVisibleRect().Size;
    }

    /// <summary>Returns the direction of a ray. Godot ignores the offset of the projection in its own function.</summary>
    private Vector3 GetRayDirection(Vector2 screenPosition)
    {
        Projection projection = _camera.Camera.GetCameraProjection();
        Vector2 size = GetScreenSize();
        float x = screenPosition.X / size.X * 2 - 1;
        float y = 1 - screenPosition.Y / size.Y * 2;
        Vector3 direction = new Vector3(
            (x + projection.Z.X) / projection.X.X,
            (y + projection.Z.Y) / projection.Y.Y,
            -1);
        return (_camera.Camera.GlobalBasis * direction).Normalized();
    }

    private float RefineIntersection(Vector3 origin, Vector3 direction, float start, float end)
    {
        for (int i = 0; i < RefinementCount; i++)
        {
            float middle = (start + end) / 2;
            if (IsBelowGround(origin + direction * middle))
            {
                end = middle;
            }
            else
            {
                start = middle;
            }
        }

        return end;
    }

    private Vector2? GetVisiblePosition(Vector3 point)
    {
        if (GetDistanceToTarget(point) > DrawDistance.Maximum)
        {
            return null;
        }

        return new Vector2(point.X, point.Z).PosMod(_mapSize);
    }

    /// <summary>Returns the point in the scene. The map repeats, so the copy next to the camera target counts.</summary>
    private Vector3 GetPoint(Vector2 mapPosition, float height)
    {
        Vector2 target = new Vector2(_camera.Target.X, _camera.Target.Z);
        Vector2 half = new Vector2(_mapSize, _mapSize) / 2;
        Vector2 position = target + (mapPosition - target + half).PosMod(_mapSize) - half;
        return new Vector3(position.X, GetGroundHeight(position) + height, position.Y);
    }

    private bool IsBelowGround(Vector3 point)
    {
        return point.Y < GetGroundHeight(new Vector2(point.X, point.Z));
    }

    private float GetGroundHeight(Vector2 position)
    {
        float distance = position.DistanceTo(new Vector2(_camera.Target.X, _camera.Target.Z));
        float drop = WorldCurvature.GetDrop(distance, _camera.Curvature, _camera.HorizonDistance);
        return _surface.GetHeight(position.X, position.Y) - drop;
    }

    private float GetDistanceToTarget(Vector3 point)
    {
        return new Vector2(point.X, point.Z).DistanceTo(new Vector2(_camera.Target.X, _camera.Target.Z));
    }
}
