using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;

public class EnduranceSpell : ISpell
{
    private const int BuffedHealth = 5;

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature);

        if (!creature.IsAlive)
            throw new InvalidOperationException("Cannot apply spell to dead creature");

        creature.Health += BuffedHealth;
        return creature;
    }
}
