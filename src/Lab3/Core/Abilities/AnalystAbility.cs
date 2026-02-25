using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;

// Before attack an enemy, increase attack by 2 until the end of combat.
public class AnalystAbility : IAbility
{
    private const int BuffPerAttack = 2;

    private class AnalystDecorator : ModifyCreatureDecorator
    {
        public AnalystDecorator(ICreature creature) : base(creature) { }

        public override void Attack(ICreature target)
        {
            ArgumentNullException.ThrowIfNull(target, nameof(target));

            Creature.Damage += BuffPerAttack;

            Creature.Attack(target);
        }

        protected override ICreature CloneWith(ICreature creatureCloned)
        {
            return new AnalystDecorator(creatureCloned);
        }
    }

    public AnalystAbility() { }

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));
        return new AnalystDecorator(creature);
    }
}
