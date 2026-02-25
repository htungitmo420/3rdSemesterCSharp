using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;

public class MagicMirrorSpell : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));

        if (!creature.IsAlive)
            throw new InvalidOperationException("Cannot apply spell to dead creature");

        (creature.Damage, creature.Health) = (creature.Health, creature.Damage);

        return creature;
    }
}
