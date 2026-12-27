using Shamanlands.Assets;
using Shamanlands.Assets.Levels;
using Shamanlands.Core.Common;
using Shamanlands.Core.People;
using Shamanlands.Game;

namespace Shamanlands.Tests.Game;

public sealed class PersonFactoryTests
{
    private readonly PersonFactory _factory = new PersonFactory(new DeterministicRandom(1));

    [Fact]
    public void Create_Warrior_ConvertsPosition()
    {
        Person person = _factory.Create(new PersonSpawn(model: 3, tribe: 1, x: 768, y: 256));

        Assert.Equal(PersonType.Warrior, person.Type);
        Assert.Equal(1, person.Tribe);
        Assert.Equal(1536, person.X);
        Assert.Equal(512, person.Y);
        Assert.InRange(person.Heading, 0, Person.HeadingUnitsPerTurn - 1);
    }

    [Fact]
    public void Create_Wildman_HasNoTribe()
    {
        Assert.Equal(Person.NoTribe, _factory.Create(new PersonSpawn(model: 1, tribe: 255, x: 0, y: 0)).Tribe);
    }

    [Fact]
    public void Create_UnknownModel_ThrowsAssetException()
    {
        Assert.Throws<AssetException>(() => _factory.Create(new PersonSpawn(model: 9, tribe: 0, x: 0, y: 0)));
    }
}
