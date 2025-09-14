using System.Collections.Immutable;
using MapleBattleSim.Lib.Bosses;
using MapleBattleSim.Lib.Classes;

namespace MapleBattleSim.Lib;

public record BossState(
    ImmutableDictionary<int, int> SkillCooldowns,
    ImmutableDictionary<int, int> MapSkillCooldowns,
    int Point
);

public record AvatarState(
    ImmutableDictionary<int, int> Buffs,
    ImmutableDictionary<int, int> SkillCooldowns,
    int Point
);

public enum BattleRole
{
    Avatar,
    Boss,
    Map,
}

public record BattleCtx();

public record BattleEvent(
    BattleRole Role,
    int Action
);

/// <summary>
/// The core class to generate/schedule the whole boss battle using _discrete event simulation_,
/// and the result is a sequence of events of the boss/avator.
///
/// Intuition:
/// <see cref="BattleScheduler"/> is like a strategy-less, skillful, cautious player:
/// -   being strategy-less, this player can only and sincerely act the most basic actions that are told by <see cref="ClassSpec.NormalAttack"/> etc.
///     and when a fatal attack is coming, this player will query <see cref="ClassSpec.PrepareForBossFatalAttack"/> for how to do;
///
/// -   being skillful, this player never mis-act, never pause;
///
/// -   being cautious, this player will assess the action from <see cref="ClassSpec.PrepareForBossFatalAttack"/>, if it won't work,
///     this player won't blindly follow the instruction, but will do the basic move, i.e. jump away, to avoid dying.
///
/// Key points:
/// -   In a boss map, simplify the position of boss/avatar to be a single _point:int_, without taking the actually area into consideration.
///     If boss and avatar are on the same point, avatar can keep attacking;
///     If boss/avatar moves to another point, the rival must walk/transport/teleport to align its point first.
/// -   The decisions made, the actions taken, of both boss and avatar, will be recorded in the resultant  event list.
/// </summary>
public class BattleScheduler
{
    public required ClassSpec Class { get; init; }
    public required PanelProp PanelProp { get; init; }
    public required BossSpec BossSpec { get; init; }

    //IReadOnlyList<BattleEvent> Run()
    //{

    //}
}
