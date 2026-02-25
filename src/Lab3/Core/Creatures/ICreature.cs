namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

public interface ICreature
{
    int Damage { get; set; }

    int Health { get; set; }

    bool IsAlive { get; }

    void Attack(ICreature target);

    void TakeDamage(int amount);

    ICreature Clone();
}
