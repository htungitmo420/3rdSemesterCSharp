using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Game.Battles;

public interface IBattle
{
    BattleResult Run(
        IReadOnlyList<ICreature> teamA,
        IReadOnlyList<ICreature> teamB);
}
