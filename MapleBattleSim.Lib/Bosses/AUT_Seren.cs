using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapleBattleSim.Lib.Bosses;
public class AUT_Seren : BossSpec
{
    public override string NameKey => "AUT_Seren";
    public override IReadOnlyList<Difficulty> Difficulties => [Difficulty.Normal, Difficulty.Hard, Difficulty.Exterme];

    public override Boss GetP1(Difficulty difficulty)
    {
        /* P1 settings:
        
        -   every 5s you get ground fire, avoid or iframe
        -   when Seren strikes, avoid or iframe
        -   when Seren rushes, short time avoid or teleport, invalidate fix-position summons.
        -   when Seren throws C-shape projectile, long time avoid or iframe.
         */
        return new Boss
        {
            NameKey = "AUT_Seren_P1",
            HP = 100L * 1000 * 1000 * 1000,
            Level = 0,
            Defense = 0,
            Skills = [],
            MapSkills = []
        };
    }

    public static Boss GetP2(Difficulty difficulty, int phase)
    {
        /* P2 settings:

        2-1:
        -   every 20s you get focused by full-screen laser, iframe or stop attacking
        -   when Seren strikes, including full-screen horizontal strike, avoid or iframe
        -   when Seren rushes, short time avoid or teleport, invalidate fix-position summons.

        2-2:
        -   triple strikes, avoid first 2 at one, and avoid the 3rd, if you iframe is not long enough, you need to avoid some of them.
        -   when Seren rushes, short time avoid or teleport, invalidate fix-position summons.

        2-3:
        -   consider TMS273 change, clock will no longer be moved forward.
        -   keeping attacks

        2-4:
        -   no action at all, bursts are all delayed.
        -   Seren heals 30%
        */
        return new Boss
        {
            NameKey = $"AUT_Seren_P2_{phase}",
            HP = 100L * 1000 * 1000 * 1000,
            Level = 0,
            Defense = 0,
            Skills = [],
            MapSkills = []
        };
    }

    public override TimeSpan GetTimeLimit(Difficulty difficulty)
    {
        throw new NotImplementedException();
    }
}
