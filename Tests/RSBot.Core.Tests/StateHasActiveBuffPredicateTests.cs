using RSBot.Core.Objects;
using RSBot.Core.Objects.Skill;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     Four call sites outside <see cref="State" /> used to walk <see cref="State.ActiveBuffs" /> themselves and
///     dereference <c>p.Record</c> unguarded, on the same list the packet processor writes to. They now go
///     through this overload, so the null handling and the locking live in one place.
/// </summary>
public class StateHasActiveBuffPredicateTests
{
    private const int SpeedDrugParam = 1752396901;

    public StateHasActiveBuffPredicateTests()
    {
        SkillReferenceFixture.Reset();
    }

    [Fact]
    public void HasActiveBuff_WhenABuffMatchesThePredicate_ReturnsTrue()
    {
        var state = new State();
        var buff = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");
        buff.Record.Params.Add(SpeedDrugParam);
        state.TryAddActiveBuff(buff);

        Assert.True(state.HasActiveBuff(record => record.Params.Contains(SpeedDrugParam)));
    }

    [Fact]
    public void HasActiveBuff_WhenNoBuffMatchesThePredicate_ReturnsFalse()
    {
        var state = new State();
        state.TryAddActiveBuff(SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A"));

        Assert.False(state.HasActiveBuff(record => record.Params.Contains(SpeedDrugParam)));
    }

    [Fact]
    public void HasActiveBuff_WhenABuffHasNoReferenceRecord_SkipsItInsteadOfThrowing()
    {
        var state = new State();
        state.TryAddActiveBuff(new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42));

        Assert.False(state.HasActiveBuff(record => record.Params.Contains(SpeedDrugParam)));
    }

    [Fact]
    public void HasActiveBuff_WhenActiveBuffsContainsNullEntry_SkipsItInsteadOfThrowing()
    {
        var state = new State();
        state.ActiveBuffs.Add(null);

        Assert.False(state.HasActiveBuff(record => record.Params.Contains(SpeedDrugParam)));
    }
}
