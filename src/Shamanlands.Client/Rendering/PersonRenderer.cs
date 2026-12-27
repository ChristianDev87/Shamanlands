using Godot;
using Shamanlands.Assets.Sprites;
using Shamanlands.Core.People;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>Draws the people of a running game with their shadows.</summary>
internal sealed class PersonRenderer
{
    // Neighbors do not move in lockstep
    private const int PhaseStep = 7;
    private const int PhaseCount = 60;

    // Each instance consists of a 3 x 4 matrix and four values for the shader
    private const int ValuesPerInstance = 16;

    private readonly IReadOnlyList<Person> _people;
    private readonly TerrainSurface _surface;
    private readonly int _mapSize;
    private readonly PersonAnimationSet _animations;
    private readonly MultiMesh _multiMesh;
    private readonly float[] _buffer;

    /// <summary>Loads the images of all people and adds the scene nodes.</summary>
    public PersonRenderer(
        Node3D parent, TerrainMaterials materials, SpriteLoader loader, IReadOnlyList<Person> people, Heightmap heightmap)
    {
        _people = people;
        _surface = new TerrainSurface(heightmap);
        _mapSize = heightmap.Grid.Size;

        SpriteAtlasBuilder atlas = new SpriteAtlasBuilder(loader);
        _animations = new PersonAnimationSet(loader, atlas);
        foreach (Person person in people)
        {
            _animations.Load(person);
        }

        ImageTexture texture = atlas.Build();
        ArrayMesh mesh = new ArrayMesh();
        SpriteMeshFactory.AddSurface(mesh, materials, "sprite_shadow", texture, isDirectional: true);
        SpriteMeshFactory.AddSurface(mesh, materials, "sprite", texture, isDirectional: true);
        _buffer = new float[people.Count * ValuesPerInstance];
        _multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseCustomData = true,
            Mesh = mesh,
        };
        _multiMesh.InstanceCount = people.Count;
        WrappedInstances.Add(parent, _multiMesh, _mapSize);
    }

    /// <summary>Updates the positions and animations.</summary>
    /// <param name="alpha">Progress from the last tick to the next one, from 0 to 1.</param>
    public void Update(float alpha)
    {
        if (_people.Count == 0)
        {
            return;
        }

        for (int i = 0; i < _people.Count; i++)
        {
            WriteInstance(_people[i], alpha, _buffer.AsSpan(i * ValuesPerInstance, ValuesPerInstance));
        }

        _multiMesh.Buffer = _buffer;
    }

    private void WriteInstance(Person person, float alpha, Span<float> values)
    {
        float x = Interpolate(person.PreviousX, person.X, alpha);
        float z = Interpolate(person.PreviousY, person.Y, alpha);

        // The z axis of the instance is the viewing direction
        Vector2 direction = new Vector2(person.DirectionX, person.DirectionY).Normalized();
        PersonAnimation animation = _animations.Get(person);

        values[0] = direction.Y;
        values[1] = 0;
        values[2] = direction.X;
        values[3] = x;
        values[4] = 0;
        values[5] = 1;
        values[6] = 0;
        values[7] = _surface.GetHeight(x, z);
        values[8] = -direction.X;
        values[9] = 0;
        values[10] = direction.Y;
        values[11] = z;
        values[12] = animation.FirstCell;
        values[13] = animation.FrameCount;
        values[14] = animation.TicksPerFrame;
        values[15] = person.Id * PhaseStep % PhaseCount;
    }

    /// <summary>Returns a position in cells between two ticks. Takes the short way across the edge of the map.</summary>
    private float Interpolate(int previous, int current, float alpha)
    {
        float start = (float)previous / Heightmap.UnitsPerCell;
        float offset = (float)current / Heightmap.UnitsPerCell - start;
        if (offset > _mapSize / 2f)
        {
            offset -= _mapSize;
        }
        else if (offset < -_mapSize / 2f)
        {
            offset += _mapSize;
        }

        return start + offset * alpha;
    }
}
