namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

public class BattleCreature : BaseCreature
{
    public BattleCreature(int damage, int health)
    {
        Damage = damage;
        Health = health;
    }

    public override void Attack(ICreature target)
    {
        ArgumentNullException.ThrowIfNull(target, nameof(target));

        if (!IsAlive || Damage <= 0) return;

        target.TakeDamage(Damage);
    }

    public override void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
    }

    public override ICreature Clone()
    {
        return new BattleCreature(Damage, Health);
    }
}
