using RSBot.Core.Objects;
using RSBot.Training.Bundle.Avoidance;
using Xunit;

namespace RSBot.Training.Tests;

public class AvoidanceBundleTests
{
    private const MonsterRarity UniqueEntry = MonsterRarity.Unique | MonsterRarity.Unique2;

    [Theory]
    [InlineData(MonsterRarity.Unique)]
    [InlineData(MonsterRarity.Unique2)]
    [InlineData(UniqueEntry)]
    public void Matches_UniqueEntry_CoversBothUniqueRarities(MonsterRarity rarity)
    {
        Assert.True(AvoidanceBundle.Matches(UniqueEntry, rarity));
    }

    [Theory]
    [InlineData(MonsterRarity.General)]
    [InlineData(MonsterRarity.Champion)]
    [InlineData(MonsterRarity.UniqueParty)]
    public void Matches_UniqueEntry_IgnoresOtherRarities(MonsterRarity rarity)
    {
        Assert.False(AvoidanceBundle.Matches(UniqueEntry, rarity));
    }

    [Theory]
    [InlineData(MonsterRarity.EliteStrong, MonsterRarity.Elite)]
    [InlineData(MonsterRarity.ChampionParty, MonsterRarity.Champion)]
    [InlineData(MonsterRarity.Event, MonsterRarity.General)]
    public void Matches_RaritiesSharingBits_AreNotMixedUp(MonsterRarity configured, MonsterRarity rarity)
    {
        Assert.False(AvoidanceBundle.Matches(configured, rarity));
    }

    [Fact]
    public void Matches_SameRarity_IsTrue()
    {
        Assert.True(AvoidanceBundle.Matches(MonsterRarity.Elite, MonsterRarity.Elite));
    }
}
