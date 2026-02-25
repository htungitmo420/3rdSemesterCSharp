using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Game.Battles;

public static class BattleRule
{
    public static bool IsValidAttacker(ICreature creature)
    {
        return creature is not null && creature.IsAlive && creature.Damage > 0;
    }

    public static bool IsValidTarget(ICreature creature)
    {
        return creature is not null && creature.IsAlive;
    }

    public static bool HasAnyAlive(IReadOnlyList<ICreature> side)
    {
        if (side is null) return false;

        for (int i = 0; i < side.Count; i++)
            if (side[i] is not null && side[i].IsAlive) return true;

        return false;
    }

    public static bool HasAnyAttacker(IReadOnlyList<ICreature> side)
    {
        if (side is null) return false;

        for (int i = 0; i < side.Count; i++)
        {
            ICreature? creature = side[i];
            if (creature is not null && creature.IsAlive && creature.Damage > 0) return true;
        }

        return false;
    }
}
