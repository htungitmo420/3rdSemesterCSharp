using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;

public class ProtectionAmuletSpell : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature);

        if (!creature.IsAlive)
            throw new InvalidOperationException("Cannot apply spell to dead creature");

        return new MagicShieldModifier().Apply(creature);
    }
}
