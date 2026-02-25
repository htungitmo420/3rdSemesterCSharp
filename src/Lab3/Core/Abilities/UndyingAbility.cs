using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;

// Can revive when receiving damage without dying.
public class UndyingAbility : IAbility
{
    private class UndyingDecorator : ModifyCreatureDecorator
    {
        private bool _revived;

        public UndyingDecorator(ICreature creature, bool revivied = false) : base(creature)
        {
            _revived = revivied;
        }

        public override void TakeDamage(int amount)
        {
            if (amount <= 0)
            {
                base.TakeDamage(amount);
                return;
            }

            int hpBefore = Creature.Health;
            base.TakeDamage(amount);

            if (!_revived && hpBefore > 0 && Creature.Health <= 0)
            {
                Creature.Health = 1;
                _revived = true;
            }
        }

        protected override ICreature CloneWith(ICreature creatureCloned)
        {
            return new UndyingDecorator(creatureCloned, _revived);
        }
    }

    public UndyingAbility() { }

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));
        return new UndyingDecorator(creature);
    }
}
