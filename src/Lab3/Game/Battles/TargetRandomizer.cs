using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3.Game.Battles;

public class TargetRandomizer
{
    private readonly Func<int, int, int> _nextInt;

    public TargetRandomizer()
    {
        _nextInt = RandomNumberGenerator.GetInt32;
    }

    public ICreature? GetRandomAttacker(IReadOnlyList<ICreature> team)
    {
        var indices = new List<int>(team.Count);

        for (int i = 0; i < team.Count; i++)
        {
            ICreature creature = team[i];
            if (creature.IsAlive && creature.Damage > 0) indices.Add(i);
        }

        if (indices.Count == 0) return null;

        int pick = _nextInt(0, indices.Count);
        return team[indices[pick]];
    }

    public ICreature? GetRandomTarget(IReadOnlyList<ICreature> enemies)
    {
        var indices = new List<int>(enemies.Count);

        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].IsAlive) indices.Add(i);
        }

        if (indices.Count == 0) return null;

        int pick = _nextInt(0, indices.Count);
        return enemies[indices[pick]];
    }
}
