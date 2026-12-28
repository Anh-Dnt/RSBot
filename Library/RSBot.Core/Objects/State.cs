using System.Collections.Generic;
using System.Linq;
using System;
using RSBot.Core.Client.ReferenceObjects;
using RSBot.Core.Network;
using RSBot.Core.Objects.Skill;

namespace RSBot.Core.Objects;

public class State
{
    /// <summary>
    ///     Gets or sets the state of the life.
    /// </summary>
    /// <value>
    ///     The state of the life.
    /// </value>
    public LifeState LifeState { get; set; }

    /// <summary>
    ///     Gets or sets the motion.
    /// </summary>
    /// <value>
    ///     The motion.
    /// </value>
    public MotionState MotionState { get; set; }

    /// <summary>
    ///     Gets or sets the state of the body.
    /// </summary>
    /// <value>
    ///     The state of the body.
    /// </value>
    public BodyState BodyState { get; set; }

    /// <summary>
    ///     Gets or sets the state of the hit.
    /// </summary>
    /// <value>
    ///     The state of the hit.
    /// </value>
    public ActionHitStateFlag HitState { get; set; }

    /// <summary>
    ///     Gets or sets the walk speed.
    /// </summary>
    /// <value>
    ///     The walk speed.
    /// </value>
    public float WalkSpeed { get; set; }

    /// <summary>
    ///     Gets or sets the run speed.
    /// </summary>
    /// <value>
    ///     The run speed.
    /// </value>
    public float RunSpeed { get; set; }

    /// <summary>
    ///     Gets or sets the berzerk speed.
    /// </summary>
    /// <value>
    ///     The berzerk speed.
    /// </value>
    public float BerzerkSpeed { get; set; }

    /// <summary>
    ///     Copies the active buffs out under the lock.
    /// </summary>
    /// <remarks>
    ///     This is a method rather than a property because it allocates: the live list cannot be handed out, so
    ///     every caller gets a copy. Prefer <see cref="HasActiveBuff(Func{RefSkill, bool})" /> for lookups.
    /// </remarks>
    /// <returns>A snapshot of the currently active buffs.</returns>
    public IReadOnlyList<SkillInfo> GetActiveBuffsSnapshot()
    {
        lock (_activeBuffsLock)
        {
            return _activeBuffs.ToArray();
        }
    }

    /// <summary>
    ///     The live active buff list. It stays private so no caller can enumerate or mutate it outside
    ///     <see cref="_activeBuffsLock" />: the packet processor thread adds and removes buffs while the botbase
    ///     thread reads them, and an unsynchronized read can observe a half-written element.
    /// </summary>
    private readonly List<SkillInfo> _activeBuffs = new();

    /// <summary>
    ///     Guards <see cref="_activeBuffs" />.
    /// </summary>
    private readonly object _activeBuffsLock = new();

    /// <summary>
    ///     Gets the active item perks.
    /// </summary>
    /// <value>
    ///     The active item perks.
    /// </value>
    public Dictionary<uint, ItemPerk> ActiveItemPerks { get; } = new();

    /// <summary>
    ///     Gets or sets the state of the PVP.
    /// </summary>
    /// <value>
    ///     The state of the PVP.
    /// </value>
    public PvpState PvpState { get; set; }

    /// <summary>
    ///     Gets or sets the state of the battle.
    /// </summary>
    /// <value>
    ///     The state of the battle.
    /// </value>
    public BattleState BattleState { get; set; }

    /// <summary>
    ///     Gets or sets the state of the scroll.
    /// </summary>
    /// <value>
    ///     The state of the scroll.
    /// </value>
    public ScrollState ScrollState { get; set; }

    /// <summary>
    ///     Gets or sets the dialog state.
    /// </summary>
    public DialogState DialogState { get; set; }

    /// <summary>
    ///     Creates a new state object by the given packet
    /// </summary>
    /// <param name="packet">The packet.</param>
    /// <returns></returns>
    public void Deserialize(Packet packet)
    {
        LifeState = (LifeState)packet.ReadByte();

        if (LifeState == 0)
            LifeState = LifeState.Alive;

        if (Game.ClientType > GameClientType.Thailand)
            packet.ReadByte(); //unkByte0

        MotionState = (MotionState)packet.ReadByte();
        BodyState = (BodyState)packet.ReadByte();

        if (Game.ClientType > GameClientType.Vietnam193)
            packet.ReadByte(); // hasRedArrowEffect

        WalkSpeed = packet.ReadFloat();
        RunSpeed = packet.ReadFloat();
        BerzerkSpeed = packet.ReadFloat();

        var buffCount = packet.ReadByte();
        for (var i = 0; i < buffCount; i++)
        {
            var id = packet.ReadUInt();
            var token = packet.ReadUInt();

            var buff = new SkillInfo(id, token);
            if (buff.Record == null)
                continue;

            if (buff.Record.Params.Contains(1701213281))
                packet.ReadBool(); //IsCreator

            AddActiveBuff(buff);
        }
    }

    /// <summary>
    ///     Gets the active buff by skill identifier.
    /// </summary>
    /// <returns></returns>
    public bool HasActiveBuff(SkillInfo skill, out SkillInfo buff)
    {
        buff = null;

        // SkillInfo.Record is a dictionary lookup on every access, so it is read once per skill instead of
        // once per comparison - and reading it twice would be a check-then-use race in the first place.
        var searched = skill?.Record;
        if (searched?.Basic_Group == null)
            return false;

        // TODO: Some buffs have Action_Overlap = 0. When filtering only by indirect criteria, such as Action_Overlap,
        // there are situations when the buff is not added, because another buff is detected as this buff (Physical Screen = Morale Screen).
        // We need to find an attribute that allows us to accurately determine the inheritance of buffs from another books (Body Deity -> Angel's Body).
        // As a temporary solution, we are filtering only the skills of one group, but in this case,
        // buffs from different books/series are not considered inheritable.
        lock (_activeBuffsLock)
        {
            foreach (var candidate in _activeBuffs)
            {
                var record = candidate?.Record;

                // Buffs whose reference record is unknown are kept for token tracking, but they cannot be
                // compared against anything.
                if (record?.Basic_Group == null)
                    continue;

                if (
                    record.Action_Overlap == searched.Action_Overlap
                    && record.Basic_Group.StartsWith(searched.Basic_Group)
                    && record.Basic_Activity == searched.Basic_Activity
                    && record.ReqCast_Weapon1 == searched.ReqCast_Weapon1
                    && record.ReqCast_Weapon2 == searched.ReqCast_Weapon2
                    && record.TargetType_Animal == searched.TargetType_Animal
                    && record.Target_Required == searched.Target_Required
                    && record.ReqLearn_Race == searched.ReqLearn_Race
                )
                {
                    buff = candidate;

                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    ///     Checks whether any active buff has a reference record matching the given predicate.
    /// </summary>
    /// <param name="predicate">The predicate, only called for buffs that have a reference record.</param>
    /// <returns>A value indicating whether a matching buff is active.</returns>
    public bool HasActiveBuff(Func<RefSkill, bool> predicate)
    {
        if (predicate == null)
            return false;

        lock (_activeBuffsLock)
        {
            foreach (var candidate in _activeBuffs)
            {
                var record = candidate?.Record;

                if (record != null && predicate(record))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Adds the buff to the active buffs.
    /// </summary>
    /// <remarks>
    ///     Buffs whose skill id does not resolve to a reference record are kept on purpose: dropping them would
    ///     break removal tracking, because the remove handler looks the buff up by its token.
    /// </remarks>
    /// <param name="buff">The buff.</param>
    public void AddActiveBuff(SkillInfo buff)
    {
        if (buff == null)
            return;

        lock (_activeBuffsLock)
        {
            _activeBuffs.Add(buff);
        }
    }

    /// <summary>
    ///     Gets the active buff by skill identifier.
    /// </summary>
    /// <returns></returns>
    public bool TryGetActiveBuff(uint token, out SkillInfo buff)
    {
        lock (_activeBuffsLock)
        {
            buff = _activeBuffs.Find(p => p != null && p.Token == token);
        }

        return buff != null;
    }

    /// <summary>
    ///     Gets the active buff by skill identifier.
    /// </summary>
    /// <returns></returns>
    public bool TryRemoveActiveBuff(uint token, out SkillInfo removedBuff)
    {
        // The lookup and the removal have to be one atomic step, otherwise two threads can remove the same
        // buff or remove one that has already been replaced.
        lock (_activeBuffsLock)
        {
            removedBuff = _activeBuffs.Find(p => p != null && p.Token == token);
            if (removedBuff == null)
                return false;

            return _activeBuffs.Remove(removedBuff);
        }
    }

    /// <summary>
    ///     Checks two active DoTs.
    /// </summary>
    /// <returns></returns>
    public bool HasTwoDots()
    {
        var dots = 0;

        lock (_activeBuffsLock)
        {
            foreach (var candidate in _activeBuffs)
            {
                // Read the record once: SkillInfo.IsDot would look it up again to reach Basic_Code.
                var basicCode = candidate?.Record?.Basic_Code;

                if (basicCode != null && basicCode.StartsWith(SkillInfo.DotPrefix) && ++dots >= 2)
                    return true;
            }
        }

        return false;
    }
}
