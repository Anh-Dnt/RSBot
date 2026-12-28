using System.Linq;
using RSBot.Core;
using RSBot.Core.Objects;

namespace RSBot.Training.Bundle.Avoidance;

internal class AvoidanceBundle : IBundle
{
    /// <summary>
    ///     Gets the avoidance list.
    /// </summary>
    /// <value>
    ///     The avoidance list.
    /// </value>
    public MonsterRarity[] AvoidanceList => PlayerConfig.GetEnums<MonsterRarity>("RSBot.Avoidance.Avoid");

    /// <summary>
    ///     Gets the preferance list.
    /// </summary>
    /// <value>
    ///     The preferance list.
    /// </value>
    public MonsterRarity[] PreferanceList => PlayerConfig.GetEnums<MonsterRarity>("RSBot.Avoidance.Prefer");

    /// <summary>
    ///     Gets the berserk list.
    /// </summary>
    /// <value>
    ///     The berserk list.
    /// </value>
    public MonsterRarity[] BerserkerList => PlayerConfig.GetEnums<MonsterRarity>("RSBot.Avoidance.Berserk");

    /// <summary>
    ///     Invokes this instance.
    /// </summary>
    public void Invoke() { }

    /// <summary>
    ///     Refreshes this instance.
    /// </summary>
    public void Refresh() { }

    public void Stop()
    {
        //Nothing to do
    }

    /// <summary>
    ///     Checks whether a configured rarity covers the rarity of a monster. The "Unique" entry is stored as
    ///     Unique | Unique2, a value no monster ever has, so it needs to be matched against both.
    /// </summary>
    /// <param name="configured">The configured rarity.</param>
    /// <param name="rarity">The rarity of the monster.</param>
    /// <returns></returns>
    internal static bool Matches(MonsterRarity configured, MonsterRarity rarity)
    {
        if (configured == rarity)
            return true;

        return configured == (MonsterRarity.Unique | MonsterRarity.Unique2)
            && rarity is MonsterRarity.Unique or MonsterRarity.Unique2;
    }

    /// <summary>
    ///     Avoids the monster.
    /// </summary>
    /// <param name="rarity">The rarity.</param>
    /// <returns></returns>
    public bool AvoidMonster(MonsterRarity rarity) => AvoidanceList.Any(r => Matches(r, rarity));

    /// <summary>
    ///     Prefers the monster.
    /// </summary>
    /// <param name="rarity">The rarity.</param>
    /// <returns></returns>
    public bool PreferMonster(MonsterRarity rarity) => PreferanceList.Any(r => Matches(r, rarity));

    /// <summary>
    ///     Use Berserk on monster.
    /// </summary>
    /// <param name="rarity">The rarity.</param>
    /// <returns></returns>
    public bool UseBerserkOnMonster(MonsterRarity rarity) => BerserkerList.Any(r => Matches(r, rarity));
}
