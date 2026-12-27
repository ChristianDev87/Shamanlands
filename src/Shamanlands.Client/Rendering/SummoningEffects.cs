using Godot;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>Creates the lights and the dust around rising stone circles. All times and distances in ticks and cells.</summary>
internal sealed class SummoningEffects
{
    // Width of a cell of the atlas at the scale of the people
    private const float NaturalSize = 1.27f / 64 * EffectAtlas.CellSize;

    // Compared with a series of screenshots of the original
    private const float SparkOpacity = 0.35f;
    private const float CloudOpacity = 0.45f;

    // Rings of stars, measured in the original
    private const int FirstRingTick = 14;
    private const int FirstGrowthTick = 15;
    private const int LastRingTick = 41;
    private const int StarsPerRing = 32;
    private const float RingGrowth = 160f / 512;
    private const float MaxRingRadius = 4;
    private const float RingRotation = 0.28f;
    private const float StarHeight = 0.45f;
    private const float StarDepthOffset = 0.3f;
    private const int LastTrailTick = 36;
    private const float TrailDuration = 6;
    private const int FirstTrailImage = 6;
    private const int TrailImageCount = 7;

    private const int SparksPerLine = 20;
    private const float SparkDuration = 4;
    private const int SparkImageCount = 6;
    private const int SecondLineDelay = 2;

    private const float DustDuration = 20;
    private const float DustDepthOffset = 0.85f;

    private const int CloudParticleCount = 32;
    private const float CloudHeight = 0.6f;
    private const float CloudSpeed = 1.1f / World.TicksPerSecond;
    private const float CloudRise = 0.7f / World.TicksPerSecond;
    private const float CloudDuration = 4;

    private const float ConversionHeight = 1;
    private const float ConversionDuration = 10;
    private const int ConversionImageCount = 9;

    private readonly ParticleRenderer _particles;
    private readonly IReadOnlyList<StoneCircle> _circles;
    private readonly TerrainSurface _surface;
    private readonly System.Random _random = new System.Random();
    private int _lastTick;

    /// <summary>Initializes the effects.</summary>
    public SummoningEffects(ParticleRenderer particles, World world)
    {
        _particles = particles;
        _circles = world.Map.Objects.StoneCircles;
        _surface = new TerrainSurface(world.Heightmap);
    }

    /// <summary>Creates the particles of all ticks since the last call.</summary>
    public void Update(double tickTime)
    {
        int endTick = StoneCircle.StoneTicks[^1] + SecondLineDelay;
        while (_lastTick < (int)tickTime && _lastTick < endTick)
        {
            _lastTick++;
            foreach (StoneCircle circle in _circles)
            {
                AddTick(circle, _lastTick);
            }
        }
    }

    /// <summary>Shows the star above a wildman who joins a tribe.</summary>
    public void AddConversion(WorldEvent worldEvent, double tickTime)
    {
        Vector2 position = new Vector2(worldEvent.X, worldEvent.Y) / Heightmap.UnitsPerCell;
        _particles.Add(new Particle
        {
            Position = position,
            Height = GetGroundHeight(position) + ConversionHeight,
            StartTick = tickTime,
            Duration = ConversionDuration,
            Size = NaturalSize,
            FirstImage = EffectAtlas.Star,
            ImageCount = ConversionImageCount,
            DepthOffset = StarDepthOffset,
        });
    }

    private void AddTick(StoneCircle circle, int tick)
    {
        Vector2 center = new Vector2(circle.Center.X + 0.5f, circle.Center.Y + 0.5f);
        if (tick >= FirstRingTick && tick <= LastRingTick)
        {
            AddRing(center, tick);
        }

        for (int i = 0; i < StoneCircle.StoneTicks.Count; i++)
        {
            Cell offset = StoneCircle.StoneOffsets[i];
            Vector2 stone = center + new Vector2(offset.X, offset.Y);
            if (tick == StoneCircle.StoneTicks[i])
            {
                AddSparkLine(center, stone, tick);
                AddDust(stone, tick);
                AddCloud(stone, tick);
            }
            else if (tick == StoneCircle.StoneTicks[i] + SecondLineDelay)
            {
                AddSparkLine(center, stone, tick);
            }
        }
    }

    private void AddRing(Vector2 center, int tick)
    {
        int age = tick - FirstRingTick;
        float radius = Math.Clamp((tick - FirstGrowthTick) * RingGrowth, 0, MaxRingRadius);

        // The rings are horizontal, even above a slope
        float height = GetGroundHeight(center) + StarHeight;
        for (int i = 0; i < StarsPerRing; i++)
        {
            float angle = age * RingRotation + i * Mathf.Tau / StarsPerRing;
            Vector2 position = center + Vector2.FromAngle(angle) * radius;
            _particles.Add(new Particle
            {
                Position = position,
                Height = height,
                StartTick = tick,
                Duration = 1,
                Size = NaturalSize,
                FirstImage = EffectAtlas.Star + age % EffectAtlas.StarCount,
                DepthOffset = StarDepthOffset,
            });
            if (tick <= LastTrailTick)
            {
                _particles.Add(new Particle
                {
                    Position = position,
                    Height = height,
                    StartTick = tick,
                    Duration = TrailDuration,
                    Size = NaturalSize,
                    FirstImage = EffectAtlas.Star + FirstTrailImage,
                    ImageCount = TrailImageCount,
                    DepthOffset = StarDepthOffset,
                });
            }
        }
    }

    private void AddSparkLine(Vector2 center, Vector2 stone, int tick)
    {
        for (int i = 1; i <= SparksPerLine; i++)
        {
            Vector2 position = center.Lerp(stone, (float)i / SparksPerLine);
            _particles.Add(new Particle
            {
                Position = position,
                Height = GetGroundHeight(position) + StarHeight,
                StartTick = tick,
                Duration = SparkDuration,
                Size = NaturalSize,
                FirstImage = EffectAtlas.Spark,
                ImageCount = SparkImageCount,
                Opacity = SparkOpacity,
            });
        }
    }

    private void AddDust(Vector2 stone, int tick)
    {
        _particles.Add(new Particle
        {
            Position = stone,
            Height = GetGroundHeight(stone),
            StartTick = tick,
            Duration = DustDuration,
            Size = NaturalSize,
            FirstImage = EffectAtlas.Dust,
            ImageCount = EffectAtlas.DustCount,
            DepthOffset = DustDepthOffset,
        });
    }

    private void AddCloud(Vector2 stone, int tick)
    {
        for (int i = 0; i < CloudParticleCount; i++)
        {
            float rise = _random.NextSingle() * 2 - 1;
            Vector2 direction = Vector2.FromAngle(i * Mathf.Tau / CloudParticleCount) *
                MathF.Sqrt(1 - rise * rise) * CloudSpeed;
            _particles.Add(new Particle
            {
                Position = stone,
                Height = GetGroundHeight(stone) + CloudHeight,
                Velocity = new Vector3(direction.X, rise * CloudRise, direction.Y),
                StartTick = tick,
                Duration = CloudDuration + _random.NextSingle(),
                Size = NaturalSize,
                FirstImage = EffectAtlas.Cloud,
                ImageCount = EffectAtlas.CloudCount,
                Opacity = CloudOpacity,
            });
        }
    }

    private float GetGroundHeight(Vector2 position)
    {
        return _surface.GetHeight(position.X, position.Y);
    }
}
