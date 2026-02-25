using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;

public abstract class ModifyCreatureDecorator : ICreature
{
    protected ModifyCreatureDecorator(ICreature creature)
    {
        Creature = creature;
    }

    public virtual int Damage
    {
        get => Creature.Damage;
        set => Creature.Damage = value;
    }

    public virtual int Health
    {
        get => Creature.Health;
        set => Creature.Health = value;
    }

    public virtual bool IsAlive => Creature.IsAlive;

    public virtual void Attack(ICreature target)
    {
        Creature.Attack(target);
    }

    public virtual void TakeDamage(int amount)
    {
        Creature.TakeDamage(amount);
    }

    public ICreature Clone()
    {
        return CloneWith(Creature.Clone());
    }

    protected abstract ICreature CloneWith(ICreature creatureCloned);

    protected ICreature Creature { get; }
}
