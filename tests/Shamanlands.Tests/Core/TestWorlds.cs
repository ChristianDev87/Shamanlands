using Shamanlands.Core.Buildings;
using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.People;
using Shamanlands.Core.Scenery;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Tests.Core;

/// <summary>Creates small worlds for tests.</summary>
internal static class TestWorlds
{
    /// <summary>Height of flat terrain.</summary>
    public const int FlatHeight = 512;

    /// <summary>Cells per side.</summary>
    public const int Size = 32;

    /// <summary>Creates row-major heights of flat terrain.</summary>
    public static int[] CreateFlatHeights()
    {
        int[] heights = new int[Size * Size];
        Array.Fill(heights, FlatHeight);
        return heights;
    }

    /// <summary>Creates a building that occupies the given cells.</summary>
    public static Building CreateBuilding(params Cell[] cells)
    {
        BuildingPlacement placement = new BuildingPlacement(0, 0, rotation: 0, cells);
        return new Building(BuildingType.Hut, tribe: 0, level: 0, style: 0, placement);
    }

    /// <summary>Creates a person in the center of a cell.</summary>
    public static PersonPlacement CreatePerson(PersonType type, int column, int row)
    {
        return new PersonPlacement(
            type, tribe: 0, GetCenter(column), GetCenter(row), directionX: 0, directionY: 1);
    }

    /// <summary>Creates a world.</summary>
    public static World Create(int[] heights, PersonPlacement[] people, Building[] buildings, Tree[] trees)
    {
        Heightmap heightmap = new Heightmap(new Grid(Size), heights);
        MapObjects objects = new MapObjects(
            people, buildings, Array.Empty<StoneCircle>(), trees, Array.Empty<Plant>());
        return new World(new GameMap(heightmap, Array.Empty<StartPosition>(), objects), seed: 1);
    }

    /// <summary>Creates a flat world in which a shaman lets her stone circle rise.</summary>
    public static World CreateWithStoneCircle(params PersonPlacement[] people)
    {
        Cell center = new Cell(16, 16);
        List<PersonPlacement> everyone = new List<PersonPlacement> { CreatePerson(PersonType.Shaman, center.X, center.Y) };
        everyone.AddRange(people);
        MapObjects objects = new MapObjects(
            everyone,
            Array.Empty<Building>(),
            new StoneCircle[] { new StoneCircle(tribe: 0, center, height: 2 * FlatHeight) },
            Array.Empty<Tree>(),
            Array.Empty<Plant>());
        Heightmap heightmap = new Heightmap(new Grid(Size), CreateFlatHeights());
        return new World(new GameMap(heightmap, Array.Empty<StartPosition>(), objects), seed: 1);
    }

    /// <summary>Creates a wildman in the center of a cell.</summary>
    public static PersonPlacement CreateWildman(int column, int row)
    {
        return new PersonPlacement(
            PersonType.Wildman, Person.NoTribe, GetCenter(column), GetCenter(row), directionX: 0, directionY: 1);
    }

    /// <summary>Runs a number of ticks.</summary>
    public static void Run(World world, int tickCount)
    {
        for (int i = 0; i < tickCount; i++)
        {
            world.Tick();
        }
    }

    /// <summary>Creates a flat world with a single person.</summary>
    public static World CreateFlat(PersonType type, params Building[] buildings)
    {
        PersonPlacement[] people = { CreatePerson(type, 8, 8) };
        return Create(CreateFlatHeights(), people, buildings, Array.Empty<Tree>());
    }

    /// <summary>Returns the position of the center of a cell.</summary>
    public static int GetCenter(int cellCoordinate)
    {
        return cellCoordinate * Heightmap.UnitsPerCell + Heightmap.UnitsPerCell / 2;
    }

    /// <summary>Runs the world until the person stands. Returns the number of ticks.</summary>
    public static int RunUntilArrival(World world, Person person, int maxTicks)
    {
        for (int i = 1; i <= maxTicks; i++)
        {
            world.Tick();
            if (person.Activity != PersonActivity.Walking)
            {
                return i;
            }
        }

        return int.MaxValue;
    }
}
