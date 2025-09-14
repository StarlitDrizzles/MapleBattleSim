using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapleBattleSim.Lib.Classes;

public class AD_T_Shadower_AdvancedDarksight : IBuffSkill
{
    public SkillId SkillId => new SkillId("V-AD-Thief", "AdvancedDarksight");

    public TimeSpan Cooldown => TimeSpan.FromSeconds(0);
    public TimeSpan CastLatency => TimeSpan.FromSeconds(0);
    public TimeSpan BuffLasting => TimeSpan.FromSeconds(200);
    public Prop Increase => new Prop(FinDmg: 0.12);
}

public class AD_T_Shadower_UltimateDarksight : IBuffSkill
{
    public SkillId SkillId => new SkillId("V-AD-Thief", "UltimateDarksight");

    public TimeSpan Cooldown => TimeSpan.FromSeconds(120);
    public TimeSpan CastLatency => default;  // let 1-click buff decides
    public TimeSpan BuffLasting => TimeSpan.FromSeconds(30);
    public Prop Increase => new Prop(FinDmg: 0.14 + 0.12);  // additional to and override AdvancedDarksight
}

public abstract class AD_T_Shadower_AssassinateBase : ISimpleAttackSkill
{
    public bool LastStrike = false;

    protected int _StrikeId => LastStrike ? 1 : 0;

    public TimeSpan Cooldown => TimeSpan.Zero;
    public TimeSpan CastLatency => LastStrike ? TimeSpan.Zero : TimeSpan.Zero;

    public abstract SkillId SkillId { get; }
    public abstract List<(double SkillDmgPer, int NumLine)> GetSkillDmgLines(HexaConfig hexa);
}

public class AD_T_Shadower_Assassinate : AD_T_Shadower_AssassinateBase
{
    public override SkillId SkillId => new SkillId("AD_T_Shadower", $"Assassinate_{_StrikeId}");
    public override List<(double SkillDmgPer, int NumLine)> GetSkillDmgLines(HexaConfig hexa)
    {
        double dmg = !LastStrike ? 273 : 495 * 1.5;
        dmg /= 100.0;

        return [(dmg, 6), (dmg * 0.7, 6)];
    }
}

public class AD_T_Shadower_AssassinateVI : AD_T_Shadower_AssassinateBase
{
    public override SkillId SkillId => new SkillId("AD_T_Shadower", $"AssassinateVI_{_StrikeId}");

    public override List<(double SkillDmgPer, int NumLine)> GetSkillDmgLines(HexaConfig hexa) {
        int M1 = hexa.MasteryLevels[0];
        double dmg = !LastStrike ? (275 + M1 * 4) : (510 + M1 * 6) * 1.5;
        dmg /= 100.0;

        return [(dmg, 6), (dmg * 0.7, 6)];
    }
}

public class AD_T_Shadower_PulverizeVI : AD_T_Shadower_AssassinateBase
{
    public override SkillId SkillId => new SkillId("AD_T_Shadower", $"PulverizeVI_{_StrikeId}");
    public override List<(double SkillDmgPer, int NumLine)> GetSkillDmgLines(HexaConfig hexa) {
        int M1 = hexa.MasteryLevels[0];
        double dmg = !LastStrike ? (300 + M1 * 6) : (595 + M1 * 8) * 1.5;
        dmg /= 100.0;

        return [(dmg, 6), (dmg * 0.7, 6)];
    }
}

public class AD_T_Shadower_V3_SonicBlow : IDistributableSkill
{
    public TimeSpan ReturnCDPerPhase => throw new NotImplementedException();

    public int NumPhases => throw new NotImplementedException();

    public IEnumerable<ISkill> Phases => throw new NotImplementedException();

    public SkillId SkillId => throw new NotImplementedException();

    public TimeSpan Cooldown => throw new NotImplementedException();

    public TimeSpan CastLatency => throw new NotImplementedException();

    public int GetNextPhaseIfSkip(int prevPhase)
    {
        throw new NotImplementedException();
    }
}

public class AD_T_Shadower : ClassSpec
{
    public override string NameKey => "AD_T_Shadower";
    public override StatCat MainStatCat => StatCat.Luk;
    public override IReadOnlyList<StatCat> ExtraStatCats => [StatCat.Dex, StatCat.Str];

    public override IReadOnlyList<ISkill> BigBursts => [
        VCommon_Region_MapleWorldIndividual.MapleBlessing,
        VCommon_Job_AdventurerThief.UltimateDarksight,
        VCommon_Job_Thief.ReadyToDie,
        SkillCommon.Link_AngelicBuster,

        new AD_T_Shadower_V3_SonicBlow()
    ];

    public override IReadOnlyList<ISkill> SmallBursts => [
        VCommon_Job_Thief.ReadyToDie,
        SkillCommon.Link_AngelicBuster,

        new AD_T_Shadower_V3_SonicBlow()
    ];

    public override IReadOnlyList<ISkill> OptionalBursts => [
        new AD_T_Shadower_V3_SonicBlow()
    ];

    public override ISkill NormalAttack => HexaConfig.MasteryLevels[0] > 0 ? new AD_T_Shadower_AssassinateVI() : new AD_T_Shadower_Assassinate();

    public override IReadOnlyList<ISkill> AttackSkills => throw new NotImplementedException();

}
