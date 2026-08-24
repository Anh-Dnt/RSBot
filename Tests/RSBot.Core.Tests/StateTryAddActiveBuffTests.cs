using RSBot.Core.Objects;
using RSBot.Core.Objects.Skill;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     Buffs must never enter <see cref="State.ActiveBuffs" /> without a usable reference record.
///     The character data parser already filtered those out, but the 0xB0BD handler did not, which is how the
///     list got poisoned in issue #2.
/// </summary>
public class StateTryAddActiveBuffTests
{
    public StateTryAddActiveBuffTests()
    {
        SkillReferenceFixture.Reset();
    }

    [Fact]
    public void TryAddActiveBuff_WithBuffWithoutReferenceRecord_IsStillTracked()
    {
        // Dropping it would break removal tracking: the 0xB072 handler would fall through to a full
        // SpawnManager scan and log "not found while trying remove buff with token" for every such buff.
        var state = new State();
        var unknown = new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42);

        var added = state.TryAddActiveBuff(unknown);

        Assert.True(added);
        Assert.Same(unknown, Assert.Single(state.ActiveBuffs));
    }

    [Fact]
    public void TryRemoveActiveBuff_WithBuffWithoutReferenceRecord_FindsItByToken()
    {
        var state = new State();
        state.TryAddActiveBuff(new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42));

        var removed = state.TryRemoveActiveBuff(42, out var buff);

        Assert.True(removed);
        Assert.NotNull(buff);
        Assert.Empty(state.ActiveBuffs);
    }

    [Fact]
    public void TryAddActiveBuff_WithNullBuff_IsRejected()
    {
        var state = new State();

        var added = state.TryAddActiveBuff(null);

        Assert.False(added);
        Assert.Empty(state.ActiveBuffs);
    }

    [Fact]
    public void TryAddActiveBuff_WithKnownBuff_IsAdded()
    {
        var state = new State();
        var buff = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");

        var added = state.TryAddActiveBuff(buff);

        Assert.True(added);
        Assert.Same(buff, Assert.Single(state.ActiveBuffs));
    }
}
