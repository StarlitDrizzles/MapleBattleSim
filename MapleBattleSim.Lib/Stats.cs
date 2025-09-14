using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapleBattleSim.Lib;

public enum StatCat
{
    Str,
    Dex,
    Int,
    Luk,
    Hp,
}


public record struct Stat(StatCat Cat, int Num, double Per, int Fin);
public record struct Att(int Num, double Per);

public record struct IED(double Per)
{
    public static IED operator +(IED ied1, IED ied2)
    {
        var r = 1 - (1 - ied1.Per) * (1 - ied2.Per);
        return new IED(r);
    }
}


public record Prop(
    ImmutableArray<Stat> Stats = default,
    Att Att = default,
    IED IED = default,
    double BossDmg = 0,
    double Dmg = 0,

    //double CriRatio // TODO only DEX classes need
    double CriDmg = 0,

    // For TMS, this is the aggregated term of the standard static FinDmg and the FinDmg from Familiar
    // i.e. the number on the stats panel.
    double FinDmg = 0
);

public record PanelProp(
    Prop Props,
    int LevelUpMainStatBase,  // For VMapleBlessing
    (double Per, int Seconds) CooldownReduction,
    double AbnormalStateDmg,  // TODO simply add to Dmg
    double BuffTimePer,  // TODO may change if allowing 3-buff Familiar
    double SummonTimePer,
    int ARC,
    int AUT
);
