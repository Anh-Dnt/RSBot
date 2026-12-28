using RSBot.Core;
using RSBot.Core.Client;
using RSBot.Core.Client.ReferenceObjects;
using RSBot.Core.Objects;
using RSBot.Core.Objects.Spawn;
using RSBot.Training.Bundle.Target;
using Xunit;

namespace RSBot.Training.Tests;

/// <summary>
///     "Counter attack weaker mobs first" must never pull the player out of the training area.
/// </summary>
public class TargetBundleTests : GlobalStateTest
{
    private const uint MonsterId = 2;
    private const uint StrongMonsterId = 3;
    private const ushort RegionId = 25000;

    private readonly Area _area = new("test", At(500), 50);

    public TargetBundleTests()
    {
        Game.ReferenceManager = new ReferenceManager();
        Game.ReferenceManager.CharacterData[MonsterId] = new RefObjChar { Level = 10 };
        Game.ReferenceManager.CharacterData[StrongMonsterId] = new RefObjChar { Level = 20 };
        Game.Player = new Player(1);
        Game.Player.Movement.Source = At(500);
    }

    [Fact]
    public void PickAttacker_WhenTheOnlyAttackerIsOutsideTheArea_ReturnsNull()
    {
        Assert.Null(TargetBundle.PickAttacker(new[] { MonsterAt(1500) }, _area));
    }

    [Fact]
    public void PickAttacker_WhenAnotherAttackerIsOutsideTheArea_ReturnsTheOneInside()
    {
        var inside = MonsterAt(600);

        Assert.Same(inside, TargetBundle.PickAttacker(new[] { MonsterAt(1500), inside }, _area));
    }

    [Fact]
    public void PickAttacker_PrefersTheWeakestOverTheFarthest()
    {
        var champion = MonsterAt(700, MonsterRarity.Champion);
        var general = MonsterAt(550);

        Assert.Same(general, TargetBundle.PickAttacker(new[] { champion, general }, _area));
    }

    [Fact]
    public void PickAttacker_WhenTheRarityIsEqual_PrefersTheLowerLevel()
    {
        var strong = MonsterAt(520, id: StrongMonsterId);
        var weak = MonsterAt(600);

        Assert.Same(weak, TargetBundle.PickAttacker(new[] { strong, weak }, _area));
    }

    [Fact]
    public void PickAttacker_WhenEquallyWeak_PrefersTheNearest()
    {
        var far = MonsterAt(700);
        var near = MonsterAt(550);

        Assert.Same(near, TargetBundle.PickAttacker(new[] { far, near }, _area));
    }

    private static Position At(float xOffset) => new(RegionId, xOffset, 500, 0);

    private static SpawnedMonster MonsterAt(
        float xOffset,
        MonsterRarity rarity = MonsterRarity.General,
        uint id = MonsterId
    )
    {
        var monster = new SpawnedMonster(id) { Rarity = rarity };
        monster.Movement.Source = At(xOffset);

        return monster;
    }
}
