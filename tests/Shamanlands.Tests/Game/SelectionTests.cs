using Shamanlands.Core.MapGeneration;
using Shamanlands.Core.People;
using Shamanlands.Core.Simulation;
using Shamanlands.Game;
using Shamanlands.Tests.Core;

namespace Shamanlands.Tests.Game;

public sealed class SelectionTests
{
    [Fact]
    public void Add_SamePersonTwice_SelectsOnce()
    {
        World world = TestWorlds.CreateFlat(PersonType.Brave);
        Selection selection = new Selection();

        selection.Add(world.People);
        selection.Add(world.People);

        Assert.Single(selection.People);
    }

    [Fact]
    public void SendSelection_SelectedPerson_StartsWalking()
    {
        GameMap map = TestWorlds.CreateFlat(PersonType.Brave).Map;
        GameSession session = new GameSession(map, seed: 1);
        session.Selection.Add(session.World.People);

        session.SendSelection(TestWorlds.GetCenter(20), TestWorlds.GetCenter(8));
        session.World.Tick();

        Assert.Equal(PersonActivity.Walking, session.World.People[0].Activity);
    }
}
