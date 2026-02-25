using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;

// Possesses Magic Shield and Attack Skill.
public class SorcererAbility : IAbility
{
    public SorcererAbility() { }

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));
        ICreature withShield = new MagicShieldModifier().Apply(creature);
        return new DoubleAttackModifier().Apply(creature);
    }
}
