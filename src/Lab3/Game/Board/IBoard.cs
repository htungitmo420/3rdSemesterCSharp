using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;

namespace Itmo.ObjectOrientedProgramming.Lab3.Game.Board;

public interface IBoard
{
    int Count { get; }

    IReadOnlyList<ICreature> Creatures { get; }

    int AddCreature(ICreature creature);

    void RemoveAt(int index);

    void ApplySpell(int index, ISpell spell);

    IReadOnlyList<ICreature> PrepareBattle();
}
