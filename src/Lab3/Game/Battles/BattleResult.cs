namespace Itmo.ObjectOrientedProgramming.Lab3.Game.Battles;

public enum BattleOutResult
{
    TeamAWin,
    TeamBWin,
    Draw,
}

public class BattleResult
{
    public BattleOutResult GetResult { get; init; }

    public int Turns { get; init; }

    public IReadOnlyList<(int Damage, int Health, bool IsAlive)> FinalTeamA { get; init; } = [];

    public IReadOnlyList<(int Damage, int Health, bool IsAlive)> FinalTeamB { get; init; } = [];
}
