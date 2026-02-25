using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;

public interface ISpell
{
    ICreature Apply(ICreature creature);
}
