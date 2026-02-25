using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;

// Copy the opponent's stats when attacking.
public class DoppelgangerAbility : IAbility
{
    private class DoppelgangerDecorator : ModifyCreatureDecorator
    {
        public DoppelgangerDecorator(ICreature creature) : base(creature) { }

        public override void Attack(ICreature target)
        {
            ArgumentNullException.ThrowIfNull(target, nameof(target));

            if (target.Damage > Creature.Damage) Creature.Damage = target.Damage;

            if (target.Health > Creature.Health) Creature.Health = target.Health;

            Creature.Attack(target);
        }

        protected override ICreature CloneWith(ICreature creatureCloned)
        {
            return new DoppelgangerDecorator(creatureCloned);
        }
    }

    public DoppelgangerAbility() { }

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));
        return new DoppelgangerDecorator(creature);
    }
}
