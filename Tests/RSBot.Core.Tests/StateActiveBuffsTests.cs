using RSBot.Core.Client.ReferenceObjects;
using RSBot.Core.Objects;
using RSBot.Core.Objects.Skill;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     Regression tests for the silent bot freeze caused by a poisoned <see cref="State.ActiveBuffs" /> list.
///     See issue #2: a null entry (or an entry without a reference record) made <see cref="State.HasActiveBuff" />
///     throw, which killed the bot task without any log output.
/// </summary>
public class StateActiveBuffsTests
{
    public StateActiveBuffsTests()
    {
        SkillReferenceFixture.Reset();
    }

    [Fact]
    public void HasActiveBuff_WhenActiveBuffsContainsNullEntry_ReturnsFalse()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");
        state.ActiveBuffs.Add(null);

        var result = state.HasActiveBuff(searched, out var found);

        Assert.False(result);
        Assert.Null(found);
    }

    [Fact]
    public void HasActiveBuff_WhenActiveBuffHasNoReferenceRecord_ReturnsFalse()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");
        state.ActiveBuffs.Add(new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42));

        var result = state.HasActiveBuff(searched, out var found);

        Assert.False(result);
        Assert.Null(found);
    }

    [Fact]
    public void HasActiveBuff_WhenActiveBuffHasNoBasicGroup_ReturnsFalse()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");

        // Same overlap so the predicate gets past the first comparison and dereferences Basic_Group.
        var groupless = SkillReferenceFixture.RegisterBuff(2, null);
        state.ActiveBuffs.Add(groupless);

        var result = state.HasActiveBuff(searched, out var found);

        Assert.False(result);
        Assert.Null(found);
    }

    [Fact]
    public void HasActiveBuff_WhenMatchingBuffIsActive_ReturnsTrue()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");
        var active = SkillReferenceFixture.RegisterBuff(2, "SKILL_GROUP_A");
        state.ActiveBuffs.Add(active);

        var result = state.HasActiveBuff(searched, out var found);

        Assert.True(result);
        Assert.Same(active, found);
    }

    [Fact]
    public void HasActiveBuff_WhenPoisonedEntryPrecedesMatch_StillFindsTheMatch()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");
        var active = SkillReferenceFixture.RegisterBuff(2, "SKILL_GROUP_A");
        state.ActiveBuffs.Add(null);
        state.ActiveBuffs.Add(active);

        var result = state.HasActiveBuff(searched, out var found);

        Assert.True(result);
        Assert.Same(active, found);
    }

    [Fact]
    public void TryGetActiveBuff_WhenActiveBuffsContainsNullEntry_ReturnsFalse()
    {
        var state = new State();
        state.ActiveBuffs.Add(null);

        var result = state.TryGetActiveBuff(42, out var found);

        Assert.False(result);
        Assert.Null(found);
    }

    [Fact]
    public void TryRemoveActiveBuff_WhenActiveBuffsContainsNullEntry_ReturnsFalse()
    {
        var state = new State();
        state.ActiveBuffs.Add(null);

        var result = state.TryRemoveActiveBuff(42, out var removed);

        Assert.False(result);
        Assert.Null(removed);
    }

    [Fact]
    public void HasTwoDots_WhenActiveBuffsContainsNullEntry_ReturnsFalse()
    {
        var state = new State();
        state.ActiveBuffs.Add(null);

        Assert.False(state.HasTwoDots());
    }

    [Fact]
    public void HasActiveBuff_WhenSearchedSkillHasNoBasicGroup_ReturnsFalse()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, null);
        state.ActiveBuffs.Add(SkillReferenceFixture.RegisterBuff(2, "SKILL_GROUP_A"));

        var result = state.HasActiveBuff(searched, out var found);

        Assert.False(result);
        Assert.Null(found);
    }
}
