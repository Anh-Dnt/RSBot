using RSBot.Core;
using RSBot.Core.Client;
using RSBot.Core.Client.ReferenceObjects;
using RSBot.Core.Objects.Skill;

namespace RSBot.Core.Tests;

/// <summary>
///     Installs a minimal <see cref="ReferenceManager" /> so <see cref="SkillInfo.Record" /> can be resolved
///     without loading the game media files.
/// </summary>
internal static class SkillReferenceFixture
{
    /// <summary>
    ///     A skill id that is deliberately never registered, so its record resolves to <c>null</c>.
    /// </summary>
    public const uint UnknownSkillId = 999999;

    public static void Reset()
    {
        Game.ReferenceManager = new ReferenceManager();
    }

    /// <summary>
    ///     Registers a buff skill and returns the matching <see cref="SkillInfo" />.
    /// </summary>
    public static SkillInfo RegisterBuff(uint id, string basicGroup, int overlap = 1)
    {
        Game.ReferenceManager.SkillData[id] = new RefSkill
        {
            ID = id,
            Basic_Code = "SKILL_" + id,
            Basic_Group = basicGroup,
            Basic_Activity = 1,
            Action_Overlap = overlap,
        };

        return new SkillInfo(id, id);
    }
}
