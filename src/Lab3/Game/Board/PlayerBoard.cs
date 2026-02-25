using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;

namespace Itmo.ObjectOrientedProgramming.Lab3.Game.Board;

public class PlayerBoard : IBoard
{
    private const int MaxCreatures = 7;

    private readonly List<ICreature> _creatures = new();

    public int Count => _creatures.Count;

    public IReadOnlyList<ICreature> Creatures => _creatures;

    public int AddCreature(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature, nameof(creature));

        if (_creatures.Count >= MaxCreatures)
            throw new InvalidOperationException($"Cannot add more than {MaxCreatures} creatures to the board");

        _creatures.Add(creature);
        return _creatures.Count - 1;
    }

    public void RemoveAt(int index)
    {
        EnsureSlot(index);
        _creatures.RemoveAt(index);
    }

    public void ApplySpell(int index, ISpell spell)
    {
        EnsureSlot(index);
        ArgumentNullException.ThrowIfNull(spell, nameof(spell));

        ICreature updated = spell.Apply(_creatures[index]);
        _creatures[index] = updated ?? throw new InvalidOperationException("Spell returned null creature");
    }

    public IReadOnlyList<ICreature> PrepareBattle()
    {
        var clones = new List<ICreature>(_creatures.Count);
        foreach (ICreature creature in _creatures)
        {
            clones.Add(creature.Clone());
        }

        return clones;
    }

    private void EnsureSlot(int index)
    {
        if ((uint)index >= (uint)_creatures.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Creature index is out of range");
    }
}
