using MapleBattleSim.Lib.Classes;

namespace MapleBattleSim.Lib.Bosses;

public enum Difficulty
{
    Easy,
    Normal,
    Hard,
    Exterme
}

public enum AttackRange
{
    Small,
    Big,
    ReversedSmall,  // being near the boss is safe
    //Unavoidable,  // Any?
}


// From both the boss and the map.
//
// Specifically for BoD or similar stuff, common attacks can be ignored,
// unless it's fatal, debuff, increasing-gauge etc.
//
// Similarly, damage can be ignored.
public interface IBossSkill
{
    SkillId SkillId { get; }
    TimeSpan Cooldown { get; }

    // Generally latency is not counted

    // No damage needed
}

// "Fatal" implies that the avatar must avoid this attack.
// This attack does not necessarily zero out avatar HP.
public interface IBossFatalAttack : IBossSkill
{
    // Zero means attacking just one frame.
    //
    // Otherwise the attack lasts, during its period, moving into its range is unacceptable
    // e.g. BlackMage P2 full-screen lighting.
    TimeSpan FatalLasting { get => TimeSpan.Zero; }

    // If AttackRange.Big, avatars have to waste more time to avoid, unless they have iframe.
    AttackRange AttackRange { get => AttackRange.Small; }
}

// Boss is invincible,
// e.g. boss teleports away; boss disappears; boss goes into mechanism; etc.
public interface IBossIFrameSkill : IBossSkill
{
    TimeSpan IFrameLasting { get; }
}

// Debuff includes
// - blindness: avatar can still attack, but no dmg.
// - sealed: avatar cannot attack, therefore cannot add counters to boss, etc.
public interface IBossDebuffSkill : IBossSkill
{
    // affected by debuff resistance stat.
    TimeSpan DebuffLasting { get; }

    // e.g. blindness decrease FinDmg by 100%.
    Prop Decrease { get; }

    bool IsSeal { get; }
}

public record BossSimpleIFrameSkill(SkillId SkillId, TimeSpan Cooldown, TimeSpan IFrameLasting, TimeSpan CastLatency = default) : IBossIFrameSkill
{ }


public abstract class BossSpec
{
    public abstract string NameKey { get; }
    public abstract IReadOnlyList<Difficulty> Difficulties { get; }

    public abstract TimeSpan GetTimeLimit(Difficulty difficulty);
    public abstract Boss GetP1(Difficulty difficulty);
}

public class Boss
{
    public required string NameKey { get; init; }
    public required Int64 HP { get; init; }
    public required int Level { get; init; }
    public required double Defense { get; init; }

    public int? ARC { get; init; } = null;
    public int? AUT { get; init; } = null;

    //public required BossSkill[] Skills { get; init; }
    //public required MapSkill[] MapSkills { get; init; }
}


public record BossNextAction(IBossSkill BossSkill, TimeSpan TillNow);

public abstract class BossStageBase<TStageState>
{
    public required TimeSpan GlobalTimeLimit { get; init; }
    public required TimeSpan StageTimeLimit { get; init; }

    public required TimeSpan GlobalTiming { get; set; }
    public TimeSpan StageTiming { get; set; } = TimeSpan.Zero;

    public required TStageState State { get; set; }

    public abstract IEnumerator<BossNextAction> RunCore();

    public IEnumerator<BossNextAction> Run()
    {
        var rc = RunCore();

        while (true)
        {
            bool next = rc.MoveNext();
            if (!next)
            {
                yield break;
            }

            BossNextAction nextAction = rc.Current;

            yield return nextAction;

            GlobalTiming += nextAction.TillNow;
            StageTiming += nextAction.TillNow;
        }
    }
}
