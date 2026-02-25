using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;

public class StrengthSpell : ISpell
{
    private const int BuffedDamage = 5;

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature);

        if (!creature.IsAlive)
            throw new InvalidOperationException("Cannot apply spell to dead creature");

        creature.Damage += BuffedDamage;
        return creature;
    }
}
