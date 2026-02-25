namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

public abstract class BaseCreature : ICreature
{
    public int Damage { get; set; }

    public int Health { get; set; }

    public bool IsAlive => Health > 0;

    public abstract void Attack(ICreature target);

    public abstract void TakeDamage(int amount);

    public abstract ICreature Clone();
}
