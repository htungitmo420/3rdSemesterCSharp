using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Game.Battles;

public class Battle : IBattle
{
    public BattleResult Run(IReadOnlyList<ICreature> teamA, IReadOnlyList<ICreature> teamB)
    {
        ArgumentNullException.ThrowIfNull(teamA);
        ArgumentNullException.ThrowIfNull(teamB);

        // new creatures list with clones of teamA and another for teamB
        var clonedTeamA = new List<ICreature>(teamA.Count);
        foreach (ICreature creature in teamA)
        {
            clonedTeamA.Add(creature.Clone());
        }

        var clonedTeamB = new List<ICreature>(teamB.Count);
        foreach (ICreature creature in teamB)
        {
            clonedTeamB.Add(creature.Clone());
        }

        var randomizer = new TargetRandomizer();

        bool turnA = true;
        int turns = 0;

        if (!BattleRule.HasAnyAttacker(clonedTeamA) && !BattleRule.HasAnyAttacker(clonedTeamB))
            return BuildResult(BattleOutResult.Draw, turns, clonedTeamA, clonedTeamB);

        while (true)
        {
            IReadOnlyList<ICreature> attackers = turnA ? clonedTeamA : clonedTeamB;
            IReadOnlyList<ICreature> defenders = turnA ? clonedTeamB : clonedTeamA;

            if (!BattleRule.HasAnyAlive(defenders))
                return BuildResult(turnA ? BattleOutResult.TeamAWin : BattleOutResult.TeamBWin, turns, clonedTeamA, clonedTeamB);

            ICreature? attacker = randomizer.GetRandomAttacker(attackers);

            if (attacker is null)
            {
                if (!BattleRule.HasAnyAttacker(clonedTeamA) && !BattleRule.HasAnyAttacker(clonedTeamB))
                    return BuildResult(BattleOutResult.Draw, turns, clonedTeamA, clonedTeamB);

                turnA = !turnA;
                continue;
            }

            ICreature? target = randomizer.GetRandomTarget(defenders);
            if (target is null)
            {
                return BuildResult(turnA ? BattleOutResult.TeamAWin : BattleOutResult.TeamBWin, turns, clonedTeamA, clonedTeamB);
            }

            attacker.Attack(target);

            turns++;
            turnA = !turnA;

            bool aAlive = BattleRule.HasAnyAlive(clonedTeamA);
            bool bAlive = BattleRule.HasAnyAlive(clonedTeamB);

            if (!aAlive && !bAlive) return BuildResult(BattleOutResult.Draw, turns, clonedTeamA, clonedTeamB);

            if (!aAlive) return BuildResult(BattleOutResult.TeamBWin, turns, clonedTeamA, clonedTeamB);
            if (!bAlive) return BuildResult(BattleOutResult.TeamAWin, turns, clonedTeamA, clonedTeamB);
        }
    }

    private static BattleResult BuildResult(BattleOutResult getResult, int turns, List<ICreature> teamA, List<ICreature> teamB)
    {
        static (int Damage, int Health, bool IsAlive) Snapshot(ICreature creature)
        {
            return (Math.Max(0, creature.Damage), Math.Max(0, creature.Health), creature.IsAlive);
        }

        var a = new (int Damage, int Health, bool IsAlive)[teamA.Count];
        for (int i = 0; i < teamA.Count; i++) a[i] = Snapshot(teamA[i]);

        var b = new (int Damage, int Health, bool IsAlive)[teamB.Count];
        for (int i = 0; i < teamB.Count; i++) b[i] = Snapshot(teamB[i]);

        return new BattleResult
        {
            GetResult = getResult,
            Turns = turns,
            FinalTeamA = a,
            FinalTeamB = b,
        };
    }
}