using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MapleBattleSim.Lib.Bosses;

namespace MapleBattleSim.Lib.Classes;


public record HexaConfig(
    int[] HexaLevels,
    int[] MasteryLevels,
    int[] EnhancementLevels
);

public interface ISkill
{
    SkillId SkillId { get; }
    TimeSpan Cooldown { get; }
    TimeSpan CastLatency { get; }
}

public interface IIFrameSkill : ISkill
{
    TimeSpan IFrameLasting { get; }
}

public interface ISimpleAttackSkill : ISkill
{
    List<(double SkillDmgPer, int NumLine)> GetSkillDmgLines(HexaConfig hexa);
}

// A _phased skill_ is a skill that have multiple phases and can skip at whatever phase.
// Repeated skill is a typical case of phased skill.
// E.g. Spider-in-Mirror.
public interface IPhasedAttackSkill : ISkill
{
    int NumPhases { get; }

    // If out-of-range, skipping means stopping. E.g. Genesis 10s iframe.
    int GetNextPhaseIfSkip(int prevPhase);

    IEnumerable<ISkill> Phases { get; }
}

// A _distributable skill_ is a skill that can be interrupted earlier and return CD.
public interface IDistributableSkill : IPhasedAttackSkill
{
    // Currently, deal with CD only, and uniformly.
    TimeSpan ReturnCDPerPhase { get; }
}

public record SimpleIFrameSkill(SkillId SkillId, TimeSpan Cooldown, TimeSpan IFrameLasting, TimeSpan CastLatency = default) : IIFrameSkill
{ }

public record SimpleAttackSkill(SkillId SkillId, TimeSpan CastLatency, (double, int) Data, TimeSpan Cooldown = default) : ISimpleAttackSkill
{
    public List<(double SkillDmgPer, int NumLine)> GetSkillDmgLines(HexaConfig hexa) => [Data];
}

public record SimpleSequentialSkill(SkillId SkillId, TimeSpan Cooldown, ISkill[] Steps) : IPhasedAttackSkill
{
    public int NumPhases => Steps.Length;
    public IEnumerable<ISkill> Phases => Steps;
    public TimeSpan CastLatency => default; // let each phase decides
    public int GetNextPhaseIfSkip(int prevPhase) => prevPhase + 1;
}


// Summoning means the any consequence of the skill can be in parallel with other actions (movement/skills) from the avatar.
public record SimpleSummonSkill(SkillId SkillId, TimeSpan Cooldown, ISkill Summoned, TimeSpan CastLatency = default) : ISkill
{}


// special: BlackMage black curse that increases FinDmg
public interface IBuffSkill : ISkill
{
    TimeSpan BuffLasting { get; }
    Prop Increase { get; }
    bool Extendable { get => false; }
}


public record SimpleBuffSkill(SkillId SkillId, TimeSpan Cooldown, TimeSpan BuffLasting, Prop Increase, bool Extendable = false, TimeSpan CastLatency = default) : IBuffSkill
{}

//[ExhaustiveMatching.Closed(
//    typeof(OnFatalAttack_RunAwayBeforeIt), typeof(OnFatalAttack_TeleportBeforeIt), typeof(OnFatalAttack_SaveIFrameForIt)
//)]
//public interface IFatalAttackResponse { }

//// TODO what if Ass count not eough, and there is time to add more till Trickblade?
//// TODO what if I can do Genesis IFrame seconds later, and before the fatal attack?
//public record OnFatalAttack_RunAwayBeforeIt(ISkill) : IFatalAttackResponse;
//public record OnFatalAttack_TeleportBeforeIt(ISkill Teleport) : IFatalAttackResponse;
//public record OnFatalAttack_SaveIFrameForIt(IIFrameSkill IFrame) : IFatalAttackResponse;


public abstract class ClassSpec
{
    public abstract string NameKey { get; }
    public abstract StatCat MainStatCat { get; }
    public abstract IReadOnlyList<StatCat> ExtraStatCats { get; }

    // 0s, shouldn't include MuGong
    public virtual IReadOnlyList<ISkill> BigBursts { get => []; }
    // 60s
    public virtual IReadOnlyList<ISkill> SmallBursts { get => []; }

    // 120s, and waiting 150s Mu Gong
    public virtual IReadOnlyList<ISkill> OptionalBursts { get => []; }

    public abstract ISkill NormalAttack { get; }

    // Cast whatever ready
    public virtual IReadOnlyList<ISkill> AttackSkills { get => []; }

    public required HexaConfig HexaConfig { get; init; }
    public required PanelProp PanelProp { get; init; }

    public virtual IFatalAttackResponse PrepareForBossFatalAttack(BattleCtx battleCtx, TimeSpan leftTime, int attackId) => new OnFatalAttack_RunAwayBeforeIt();

    public virtual int OnDmgCalculation() => 0;
}
