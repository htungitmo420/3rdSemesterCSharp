using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

public class DoubleAttackModifier : IModifier
{
    private class DoubleAttackDecorator : ModifyCreatureDecorator
    {
        public DoubleAttackDecorator(ICreature creature) : base(creature) { }

        public override void Attack(ICreature target)
        {
            ArgumentNullException.ThrowIfNull(target, nameof(target));

            if (!Creature.IsAlive || Creature.Damage <= 0) return;

            Creature.Attack(target);

            if (Creature.IsAlive && Creature.Damage > 0)
                Creature.Attack(target);
        }

        protected override ICreature CloneWith(ICreature creatureCloned)
        {
            return new DoubleAttackDecorator(creatureCloned);
        }
    }

    public DoubleAttackModifier() { }

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));
        return new DoubleAttackDecorator(creature);
    }
}
