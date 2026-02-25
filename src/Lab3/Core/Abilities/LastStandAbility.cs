using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;

// Double attack stat until the end of combat when receiving damage without dying.
public class LastStandAbility : IAbility
{
    private class LastStandDecorator : ModifyCreatureDecorator
    {
        public LastStandDecorator(ICreature creature) : base(creature) { }

        public override void TakeDamage(int amount)
        {
            if (amount <= 0)
            {
                base.TakeDamage(amount);
                return;
            }

            int hpBefore = Creature.Health;
            base.TakeDamage(amount);

            bool nonLethal = Creature.Health > 0 && Creature.Health < hpBefore;

            if (nonLethal && Creature.Damage > 0)
            {
                Creature.Damage *= 2;
            }
        }

        protected override ICreature CloneWith(ICreature creatureCloned)
        {
            return new LastStandDecorator(creatureCloned);
        }
    }

    public LastStandAbility() { }

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));
        return new LastStandDecorator(creature);
    }
}
