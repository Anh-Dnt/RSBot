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
    private const ushort RegionId = 25000;

    private readonly Area _area = new("test", At(500), 50);

    public TargetBundleTests()
    {
        Game.ReferenceManager = new ReferenceManager();
        Game.ReferenceManager.CharacterData[MonsterId] = new RefObjChar();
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

    private static Position At(float xOffset) => new(RegionId, xOffset, 500, 0);

    private static SpawnedMonster MonsterAt(float xOffset)
    {
        var monster = new SpawnedMonster(MonsterId);
        monster.Movement.Source = At(xOffset);

        return monster;
    }
}
