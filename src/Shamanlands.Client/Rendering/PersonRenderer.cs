using Godot;
using Shamanlands.Assets.Sprites;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;

namespace Shamanlands.Client.Rendering;

/// <summary>
/// Draws the people of a running game with their shadows the arrows above the selected ones and the brackets around the one
/// under the mouse.
/// </summary>
internal sealed class PersonRenderer
{
    // Neighbors do not move in lockstep
    private const int PhaseStep = 7;
    private const int PhaseCount = 60;

    // Each instance consists of a 3 x 4 matrix and four values for the shader
    private const int ValuesPerInstance = 16;

    private readonly IReadOnlyList<Person> _people;
    private readonly Selection _selection;
    private readonly TerrainSurface _surface;
    private readonly int _mapSize;
    private readonly PersonAnimationSet _animations;
    private readonly MultiMesh _multiMesh;
    private readonly MultiMesh _arrowMultiMesh;
    private readonly float[] _buffer;
    private readonly float[] _arrowBuffer;
    private readonly MultiMesh _bracketMultiMesh;
    private readonly float[] _bracketBuffer = new float[ValuesPerInstance];

    /// <summary>Loads the images of all people and adds the scene nodes.</summary>
    public PersonRenderer(Node3D parent, TerrainMaterials materials, SpriteLoader loader, GameSession session)
    {
        World world = session.World;
        _people = world.People;
        _selection = session.Selection;
        _surface = new TerrainSurface(world.Heightmap);
        _mapSize = world.Heightmap.Grid.Size;

        SpriteAtlasBuilder atlas = new SpriteAtlasBuilder(loader);
        _animations = new PersonAnimationSet(loader, atlas);
        foreach (Person person in _people)
        {
            _animations.Load(person.Type, person.Tribe);
        }

        foreach (StoneCircle circle in world.Map.Objects.StoneCircles)
        {
            // Wildmen inside the circle become braves
            _animations.Load(PersonType.Brave, circle.Tribe);
        }

        ImageTexture texture = atlas.Build();
        ArrayMesh mesh = new ArrayMesh();
        SpriteMeshFactory.AddSurface(mesh, materials, "sprite_shadow", texture, isDirectional: true);
        SpriteMeshFactory.AddSurface(mesh, materials, "sprite", texture, isDirectional: true);
        _buffer = new float[_people.Count * ValuesPerInstance];
        _multiMesh = CreateMultiMesh(mesh, _people.Count);
        WrappedInstances.Add(parent, _multiMesh, _mapSize);

        _arrowBuffer = new float[_buffer.Length];
        ImageTexture imageSizes = atlas.BuildSizes();
        _arrowMultiMesh = CreateMultiMesh(CreateMarkerMesh(materials, "selection_arrow", imageSizes), _people.Count);
        WrappedInstances.Add(parent, _arrowMultiMesh, _mapSize);
        _bracketMultiMesh = CreateMultiMesh(CreateMarkerMesh(materials, "person_brackets", imageSizes), instanceCount: 1);
        WrappedInstances.Add(parent, _bracketMultiMesh, _mapSize);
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
        UpdateArrows(alpha);
        UpdateBrackets(alpha);
    }

    private static MultiMesh CreateMultiMesh(Mesh mesh, int instanceCount)
    {
        // The formats can only be changed while there are no instances
        MultiMesh multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseCustomData = true,
            Mesh = mesh,
        };
        multiMesh.InstanceCount = instanceCount;
        return multiMesh;
    }

    private static QuadMesh CreateMarkerMesh(TerrainMaterials materials, string shaderName, ImageTexture imageSizes)
    {
        ShaderMaterial material = materials.CreateObjectMaterial(shaderName);
        material.SetShaderParameter("columns", SpriteAtlasBuilder.Columns);
        material.SetShaderParameter("image_sizes", imageSizes);
        return new QuadMesh { Material = material };
    }

    private void UpdateArrows(float alpha)
    {
        IReadOnlyList<Person> selectedPeople = _selection.People;
        for (int i = 0; i < selectedPeople.Count; i++)
        {
            WriteInstance(selectedPeople[i], alpha, _arrowBuffer.AsSpan(i * ValuesPerInstance, ValuesPerInstance));
        }

        _arrowMultiMesh.VisibleInstanceCount = selectedPeople.Count;
        if (selectedPeople.Count > 0)
        {
            _arrowMultiMesh.Buffer = _arrowBuffer;
        }
    }

    private void UpdateBrackets(float alpha)
    {
        Person? person = _selection.HoveredPerson;
        if (person is null)
        {
            _bracketMultiMesh.VisibleInstanceCount = 0;
            return;
        }

        WriteInstance(person, alpha, _bracketBuffer);
        _bracketMultiMesh.VisibleInstanceCount = 1;
        _bracketMultiMesh.Buffer = _bracketBuffer;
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
