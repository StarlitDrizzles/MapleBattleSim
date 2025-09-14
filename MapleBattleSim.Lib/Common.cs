using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapleBattleSim.Lib;

public record SkillId(string CatKey, string SkillKey)
{
    public static SkillId Empty = new SkillId("", "");
}

