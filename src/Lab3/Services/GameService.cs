using Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;
using Itmo.ObjectOrientedProgramming.Lab3.Game.Battles;
using Itmo.ObjectOrientedProgramming.Lab3.Game.Board;

namespace Itmo.ObjectOrientedProgramming.Lab3.Services;

public class GameService
{
    private readonly ICreatureCatalog _catalog;
    private readonly IBattle _battle;

    public GameService(ICreatureCatalog catalog, IBattle battle)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _battle = battle ?? throw new ArgumentNullException(nameof(battle));
    }

    public IBoard CrateBoard()
    {
        return new PlayerBoard();
    }

    public ICreature Spawn(string catalogKey)
    {
        return string.IsNullOrWhiteSpace(catalogKey)
            ? throw new ArgumentException("Catalog key must not be empty", nameof(catalogKey))
            : _catalog.Create(catalogKey);
    }

    public int AddCreatureCatalog(IBoard board, string catalogKey)
    {
        ArgumentNullException.ThrowIfNull(board);
        ICreature creature = Spawn(catalogKey);
        return board.AddCreature(creature);
    }

    public int AddExistCreature(IBoard board, ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(board);
        ArgumentNullException.ThrowIfNull(creature);

        return board.AddCreature(creature);
    }

    public void ApplySpell(IBoard board, int index, ISpell spell)
    {
        ArgumentNullException.ThrowIfNull(board);
        ArgumentNullException.ThrowIfNull(spell);

        board.ApplySpell(index, spell);
    }

    public BattleResult Fight(IBoard boardA, IBoard boardB)
    {
        ArgumentNullException.ThrowIfNull(boardA);
        ArgumentNullException.ThrowIfNull(boardB);

        IReadOnlyList<ICreature> teamA = boardA.PrepareBattle();
        IReadOnlyList<ICreature> teamB = boardB.PrepareBattle();

        return _battle.Run(teamA, teamB);
    }
}
