using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapleBattleSim.Lib.Bosses;

public class FrozenEnemy
{
    public static Boss Instance = new Boss
    {
        NameKey = "FrozenEnemy",
        HP = long.MaxValue,
        Level = 0,
        Defense = 0,
        Skills = [],
        MapSkills = []
    };
}
