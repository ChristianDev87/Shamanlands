using Godot;

namespace Shamanlands.Client.Rendering;

/// <summary>Draws the particles of all effects.</summary>
internal sealed class ParticleRenderer
{
    private const int MaxParticleCount = 4096;

    private readonly MultiMesh _multiMesh;
    private readonly List<Particle> _particles = new List<Particle>();

    /// <summary>Adds the scene nodes.</summary>
    public ParticleRenderer(Node3D parent, TerrainMaterials materials, EffectAtlas atlas, int mapSize)
    {
        ShaderMaterial material = materials.CreateObjectMaterial("particle");
        material.SetShaderParameter("atlas", atlas.CreateTexture());
        material.SetShaderParameter("columns", EffectAtlas.Columns);
        material.SetShaderParameter("cell_size", (float)EffectAtlas.CellSize);
        _multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseCustomData = true,
            Mesh = new QuadMesh { Material = material },
        };
        _multiMesh.InstanceCount = MaxParticleCount;
        _multiMesh.VisibleInstanceCount = 0;
        WrappedInstances.Add(parent, _multiMesh, mapSize);
    }

    /// <summary>Adds a particle.</summary>
    public void Add(Particle particle)
    {
        _particles.Add(particle);
    }

    /// <summary>Moves all particles and removes the old ones.</summary>
    public void Update(double tickTime)
    {
        int count = 0;
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            Particle particle = _particles[i];
            float age = (float)(tickTime - particle.StartTick);
            if (age >= particle.Duration)
            {
                _particles.RemoveAt(i);
            }
            else if (age >= 0 && count < MaxParticleCount)
            {
                WriteInstance(count, particle, age);
                count++;
            }
        }

        _multiMesh.VisibleInstanceCount = count;
    }

    private void WriteInstance(int index, Particle particle, float age)
    {
        float x = particle.Position.X + particle.Velocity.X * age;
        float z = particle.Position.Y + particle.Velocity.Z * age;
        float y = particle.Height + particle.Velocity.Y * age;
        int image = particle.FirstImage + (int)(age / particle.Duration * particle.ImageCount);
        _multiMesh.SetInstanceTransform(index, new Transform3D(Basis.Identity, new Vector3(x, y, z)));
        _multiMesh.SetInstanceCustomData(index, new Color(image, particle.Size, particle.DepthOffset, particle.Opacity));
    }
}
