using RSBot.Core.Objects;
using RSBot.Core.Objects.Skill;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     Regression tests for the silent bot freeze caused by a poisoned active buff list. See issue #2: buffs
///     whose skill id does not resolve to a reference record are tracked on purpose, so every lookup has to
///     cope with them instead of dereferencing them blindly.
/// </summary>
public class StateActiveBuffsTests
{
    public StateActiveBuffsTests()
    {
        SkillReferenceFixture.Reset();
    }

    [Fact]
    public void HasActiveBuff_WhenActiveBuffHasNoReferenceRecord_ReturnsFalse()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");
        state.AddActiveBuff(new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42));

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
        state.AddActiveBuff(SkillReferenceFixture.RegisterBuff(2, null));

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
        state.AddActiveBuff(active);

        var result = state.HasActiveBuff(searched, out var found);

        Assert.True(result);
        Assert.Same(active, found);
    }

    [Fact]
    public void HasActiveBuff_WhenAnUnknownBuffPrecedesTheMatch_StillFindsTheMatch()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, "SKILL_GROUP_A");
        var active = SkillReferenceFixture.RegisterBuff(2, "SKILL_GROUP_A");
        state.AddActiveBuff(new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42));
        state.AddActiveBuff(active);

        var result = state.HasActiveBuff(searched, out var found);

        Assert.True(result);
        Assert.Same(active, found);
    }

    [Fact]
    public void HasTwoDots_WhenActiveBuffHasNoReferenceRecord_ReturnsFalse()
    {
        var state = new State();
        state.AddActiveBuff(new SkillInfo(SkillReferenceFixture.UnknownSkillId, 42));

        Assert.False(state.HasTwoDots());
    }

    [Fact]
    public void HasActiveBuff_WhenSearchedSkillHasNoBasicGroup_ReturnsFalse()
    {
        var state = new State();
        var searched = SkillReferenceFixture.RegisterBuff(1, null);
        state.AddActiveBuff(SkillReferenceFixture.RegisterBuff(2, "SKILL_GROUP_A"));

        var result = state.HasActiveBuff(searched, out var found);

        Assert.False(result);
        Assert.Null(found);
    }
}
