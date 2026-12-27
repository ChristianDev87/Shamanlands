using Shamanlands.Assets;
using Shamanlands.Assets.Buildings;
using Shamanlands.Assets.Levels;
using Shamanlands.Core.Buildings;
using Shamanlands.Core.Common;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Game;

/// <summary>Creates buildings from the objects of an original level.</summary>
public sealed class BuildingFactory
{
    private const int UnitsPerHalfCell = Heightmap.UnitsPerCell / 2;
    private const int MapWidth = LevelMap.Size * Heightmap.UnitsPerCell;
    private const int TribeCount = 4;
    private const int RotationCount = 4;

    private readonly IReadOnlyList<BuildingShape> _shapes;
    private readonly DeterministicRandom _random;

    /// <summary>Initializes the factory.</summary>
    /// <param name="shapes">The floor plans of the original.</param>
    /// <param name="random">Selects the look of the huts. The original picks it at random as well.</param>
    public BuildingFactory(IReadOnlyList<BuildingShape> shapes, DeterministicRandom random)
    {
        _shapes = shapes;
        _random = random;
    }

    /// <summary>Creates a building.</summary>
    /// <exception cref="AssetException">The building type is unknown.</exception>
    public Building Create(BuildingSpawn spawn)
    {
        BuildingType type = GetBuildingType(spawn.Model);
        int level = 0;
        int style = 0;
        if (type == BuildingType.Hut)
        {
            level = spawn.Model - 1;
            style = _random.Next(Building.HutStyleCount);
        }

        int tribe = spawn.Tribe;
        if (tribe >= TribeCount)
        {
            tribe = Building.NoTribe;
        }

        return new Building(type, tribe, level, style, CreatePlacement(type, spawn));
    }

    private BuildingPlacement CreatePlacement(BuildingType type, BuildingSpawn spawn)
    {
        BuildingShape shape = _shapes[GetFirstShape(type) + spawn.Rotation];
        Cell topLeft = new Cell(spawn.Column - shape.AnchorColumn, spawn.Row - shape.AnchorRow);
        List<Cell> cells = new List<Cell>();
        for (int i = 0; i < shape.OccupiedCells.Count; i++)
        {
            if (shape.OccupiedCells[i])
            {
                cells.Add(topLeft + new Cell(i % shape.Width, i / shape.Width));
            }
        }

        // The original counts clockwise
        int rotation = (RotationCount - spawn.Rotation) % RotationCount;
        Cell offset = Rotate(GetCenterOffset(type), rotation);
        int x = topLeft.X * Heightmap.UnitsPerCell + (shape.Width - offset.X) * UnitsPerHalfCell;
        int y = topLeft.Y * Heightmap.UnitsPerCell + (shape.Depth - offset.Y) * UnitsPerHalfCell;
        return new BuildingPlacement(Wrap(x), Wrap(y), rotation, cells);
    }

    private static int Wrap(int position)
    {
        return (position % MapWidth + MapWidth) % MapWidth;
    }

    private static Cell Rotate(Cell offset, int quarterTurns)
    {
        for (int i = 0; i < quarterTurns; i++)
        {
            offset = new Cell(offset.Y, -offset.X);
        }

        return offset;
    }

    /// <summary>
    /// Returns the distance from the model origin to the center of the floor plan in half cells, for rotation 0.
    /// </summary>
    private static Cell GetCenterOffset(BuildingType type)
    {
        switch (type)
        {
            case BuildingType.Temple:
                return new Cell(0, 1);
            case BuildingType.BoatHut:
                return new Cell(0, 2);
            case BuildingType.AirshipHut:
                return new Cell(2, 2);
            default:
                return new Cell(0, 0);
        }
    }

    /// <summary>Returns the index of the shape for rotation 0, as stored in objects/OBJS0-0.DAT.</summary>
    private static int GetFirstShape(BuildingType type)
    {
        switch (type)
        {
            case BuildingType.GuardTower:
                return 1;
            case BuildingType.SpyHut:
                return 5;
            case BuildingType.WarriorHut:
                return 9;
            case BuildingType.Prison:
                return 15;
            case BuildingType.FirewarriorHut:
                return 35;
            case BuildingType.Hut:
                return 39;
            case BuildingType.BoatHut:
                return 43;
            case BuildingType.AirshipHut:
                return 47;
            case BuildingType.Temple:
                return 55;
            case BuildingType.Vault:
                return 59;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown building type.");
        }
    }

    // The numbers are the M_BUILDING constants of the original
    private static BuildingType GetBuildingType(int model)
    {
        switch (model)
        {
            case 1:
            case 2:
            case 3:
                return BuildingType.Hut;
            case 4:
                return BuildingType.GuardTower;
            case 5:
                return BuildingType.Temple;
            case 6:
                return BuildingType.SpyHut;
            case 7:
                return BuildingType.WarriorHut;
            case 8:
                return BuildingType.FirewarriorHut;
            case 13:
            case 14:
                return BuildingType.BoatHut;
            case 15:
            case 16:
                return BuildingType.AirshipHut;
            case 18:
                return BuildingType.Vault;
            case 19:
                return BuildingType.Prison;
            default:
                throw new AssetException("levels", $"Unknown building {model}.");
        }
    }
}
