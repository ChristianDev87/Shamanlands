using Shamanlands.Core;
using Shamanlands.Original;
using Shamanlands.Session;

namespace Shamanlands.Tests;

public sealed class MissionTests
{
    [Fact]
    public void Heights_and_places_of_the_original_fit_this_game()
    {
        int[] heights = new int[MissionMap.Size * MissionMap.Size];
        heights[1] = 256;
        MapLayout map = Mission.LayoutOf(new MissionMap(heights, [new Shaman(Tribe: 0, X: 2688, Y: 512)]));
        Assert.Equal(Terrain.CellSize, map.Terrain.Height(new Cell(1, 0)));
        Assert.Equal([new Cell(5, 1)], map.Starts);
    }

    [Fact]
    public void Without_a_start_view_the_camera_shows_the_first_tribe()
    {
        var grid = new Grid(8);
        var map = new MapLayout(new Terrain(grid, new int[grid.CellCount]), [new Cell(2, 3), new Cell(6, 6)]);
        Assert.Equal(new CameraStart(2560, 3584, 256), CameraStart.AtFirstTribe(map));
    }

    // Only where the original is installed, never on GitHub
    [Fact]
    public void All_missions_of_the_installed_original_can_be_loaded()
    {
        var installation = Installation.Find();
        Assert.SkipWhen(installation is null, "The original is not installed");
        for (int number = 1; number <= Mission.Count; number++)
        {
            var mission = Mission.Load(installation, number);
            Assert.NotEmpty(mission.Map.Starts);
            // The highest mountain is as high as four cells are wide
            Assert.InRange(mission.Map.Terrain.Heights.ToArray().Max(), 1, 4 * Terrain.CellSize);
        }
    }
}
