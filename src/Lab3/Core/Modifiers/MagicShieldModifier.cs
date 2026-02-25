using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

public class MagicShieldModifier : IModifier
{
    private class MagicShieldDecorator : ModifyCreatureDecorator
    {
        private bool _isActive;

        public MagicShieldDecorator(ICreature creature, bool isActive = true) : base(creature)
        {
            _isActive = isActive;
        }

        public override void TakeDamage(int amount)
        {
            if (_isActive && amount > 0)
            {
                _isActive = false;
                return;
            }

            base.TakeDamage(amount);
        }

        protected override ICreature CloneWith(ICreature creatureCloned)
        {
            var clone = new MagicShieldDecorator(creatureCloned, isActive: _isActive);
            return clone;
        }
    }

    public MagicShieldModifier() { }

    public ICreature Apply(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));
        return new MagicShieldDecorator(creature);
    }
}
