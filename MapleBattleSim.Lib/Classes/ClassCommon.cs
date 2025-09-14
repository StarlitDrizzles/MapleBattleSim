using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapleBattleSim.Lib.Classes;

public static partial class KnownSkillIds
{
    //public static SkillId 

    public static SkillId Common_MuGong = new SkillId("Common", "MuGong");
    public static SkillId Common_Link_AngelicBuster = new SkillId("Common_Link", "AngelicBuster");
    public static SkillId Common_Hyper_EpicAdventure = new SkillId("Common_Hyper", "EpicAdventure");

    public static SkillId Common_V_SpiderInMirror = new SkillId("Common_V", "SpiderInMirror");
    public static SkillId Common_V_SolarCrest = new SkillId("Common_V", "SolarCrest");

    public static SkillId Common_BossBuff_BlackMage_BlackCurse = new SkillId("Common", "BossBuff_BlackMage_BlackCurse");

    public static SkillId Common_V_MapleBlessing = new SkillId("Common_V", "MapleBlessing");

    public static SkillId V_Thief_ReadyToDie = new SkillId("V_Thief", "ReadyToDie");
    public static SkillId V_AD_Thief_UltimateDarksight = new SkillId("V_AD_Thief", "UltimateDarksight");
}

public class SkillCommon
{
    //public static SkillId HeroEcho = new SkillId("Common", "HeroEcho");

    public record VCorePeriodicAttack(string NameKey, (double, int) Data): IPhasedAttackSkill
    {
        // SkillId no need to be translated, debug only.
        public SkillId SkillId => new SkillId("Common_V", $"{NameKey}_Periodic");
        public TimeSpan Cooldown => default;
        public TimeSpan CastLatency => TimeSpan.FromSeconds(0.6);

        public int NumPhases => throw new NotImplementedException();

        public IEnumerable<ISkill> Phases => throw new NotImplementedException();

        public int GetNextPhaseIfSkip(int prevPhase) => NumPhases; // TODO really attack

        public List<(double SkillDmgPer, int NumLine)> GetSkillDmgLines(HexaConfig hexa) => [Data];
    }

    public static ISkill V_SpiderInMirror = new SimpleSequentialSkill(
        KnownSkillIds.Common_V_SpiderInMirror,
        TimeSpan.FromSeconds(250),
        [
            new SimpleAttackSkill(
                new SkillId("Common_V", "SpiderAOE"), TimeSpan.FromSeconds(1), (9.9, 15)
            ),
            new SimpleSummonSkill(
                new SkillId("Common_V", "SpiderSummon"), TimeSpan.Zero,
                new VCorePeriodicAttack("SpiderInMirror", (0.385, 8 * 10))
            )
        ]
    );

    public static ISkill V_SolarCrest = new SimpleSequentialSkill(
        KnownSkillIds.Common_V_SolarCrest,
        TimeSpan.FromSeconds(250),
        [
            new SimpleAttackSkill(
                new SkillId("Common_V", "SolarAOE"), TimeSpan.FromSeconds(1), (16.5, 12)
            ),
            new SimpleSummonSkill(
                new SkillId("Common_V", "SolarSummon"), TimeSpan.Zero,
                new VCorePeriodicAttack("SolarCrest", (0.605, 6))
            )
        ]
    );

    public static IBuffSkill MuGong = new SimpleBuffSkill(
        KnownSkillIds.Common_MuGong,
        Cooldown: TimeSpan.FromSeconds(150),
        BuffLasting: TimeSpan.FromSeconds(60),
        Increase: new Prop(Att: new Att(Num: 0, Per: 1.0)),
        CastLatency: TimeSpan.FromSeconds(0.5)
    );

    public static IBuffSkill Link_AngelicBuster = new SimpleBuffSkill(
        KnownSkillIds.Common_Link_AngelicBuster,
        Cooldown: TimeSpan.FromSeconds(60),
        BuffLasting: TimeSpan.FromSeconds(10),
        Increase: new Prop(Dmg: 0.45),
        CastLatency: TimeSpan.FromSeconds(0)  // 1-click buff
    );

    // the hyper skill that increase 10% dmg
    public static IBuffSkill Hyper_Epic = new SimpleBuffSkill(
        KnownSkillIds.Common_Hyper_EpicAdventure,
        Cooldown: TimeSpan.FromSeconds(120),
        BuffLasting: TimeSpan.FromSeconds(60),
        Increase: new Prop(Dmg: 0.1),
        CastLatency: TimeSpan.FromSeconds(0)  // 1-click buff
    );

    public static IBuffSkill BossBuff_BlackMage_BlackCurse = new SimpleBuffSkill(
        KnownSkillIds.Common_BossBuff_BlackMage_BlackCurse,
        Cooldown: TimeSpan.FromSeconds(0),
        BuffLasting: TimeSpan.FromSeconds(10),
        Increase: new Prop(FinDmg: 0.1),
        CastLatency: TimeSpan.FromSeconds(0)
    );
}

public class Skill_MapleBlessing : ISkill
{
    public SkillId SkillId => KnownSkillIds.Common_V_MapleBlessing;

    public TimeSpan Cooldown => TimeSpan.FromSeconds(120);

    public TimeSpan CastLatency => TimeSpan.Zero;  // let 1-click buff decide

}

public class VCommon_Region_MapleWorldIndividual
{
    public static Skill_MapleBlessing MapleBlessing = new Skill_MapleBlessing();
}


public class VCommon_Job_Thief
{
    // ignore poisonburst

    public static SimpleBuffSkill ReadyToDie = new SimpleBuffSkill(
        KnownSkillIds.V_Thief_ReadyToDie,
        Cooldown: TimeSpan.FromSeconds(60),
        BuffLasting: TimeSpan.FromSeconds(15),
        Increase: new Prop(FinDmg: 0.24)
    );
}

public class VCommon_Job_AdventurerThief
{
    public static SimpleBuffSkill UltimateDarksight = new SimpleBuffSkill(
        KnownSkillIds.V_AD_Thief_UltimateDarksight,
        Cooldown: TimeSpan.FromSeconds(120),
        BuffLasting: TimeSpan.FromSeconds(30),
        Increase: new Prop(FinDmg: 0.14)  // additional to AdvancedDarksight, Shadower etc. cannot use this Skill def.
    );
}

