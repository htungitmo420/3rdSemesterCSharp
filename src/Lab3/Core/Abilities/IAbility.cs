using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;

public interface IAbility
{
    ICreature Apply(ICreature creature);
}
