using RSBot.Core.Objects;
using RSBot.Core.Objects.Skill;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     The active buff list is only reachable through <see cref="State" />, so adding is the one way in.
/// </summary>
public class StateAddActiveBuffTests
{
    public StateAddActiveBuffTests()
    {
        SkillReferenceFixture.Reset();
    }

    [Fact]
    public void AddActiveBuff_WithBuffWithoutReferenceRecord_IsStillTracked()
    {
        // Dropping it would break removal tracking: the 0xB072 handler would fall through to a full
        // SpawnManager scan and log "not found while trying remove buff with token" for every such buff.
        var state = new State();
        var unknown = new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42);

        state.AddActiveBuff(unknown);

        Assert.Same(unknown, Assert.Single(state.GetActiveBuffsSnapshot()));
    }

    [Fact]
    public void AddActiveBuff_WithNullBuff_IsIgnored()
    {
        var state = new State();

        state.AddActiveBuff(null);

        Assert.Empty(state.GetActiveBuffsSnapshot());
    }

    [Fact]
    public void AddActiveBuff_WithKnownBuff_IsAdded()
    {
        var state = new State();
        var buff = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");

        state.AddActiveBuff(buff);

        Assert.Same(buff, Assert.Single(state.GetActiveBuffsSnapshot()));
    }

    [Fact]
    public void GetActiveBuffsSnapshot_ReturnsACopy_SoCallersCannotMutateTheLiveList()
    {
        var state = new State();
        state.AddActiveBuff(SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A"));

        var first = state.GetActiveBuffsSnapshot();
        state.AddActiveBuff(SkillReferenceFixture.RegisterBuff(2, "SKILL_GROUP_B"));

        Assert.Single(first);
        Assert.Equal(2, state.GetActiveBuffsSnapshot().Count);
    }

    [Fact]
    public void TryRemoveActiveBuff_WithBuffWithoutReferenceRecord_FindsItByToken()
    {
        var state = new State();
        state.AddActiveBuff(new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42));

        var removed = state.TryRemoveActiveBuff(42, out var buff);

        Assert.True(removed);
        Assert.NotNull(buff);
        Assert.Empty(state.GetActiveBuffsSnapshot());
    }
}
