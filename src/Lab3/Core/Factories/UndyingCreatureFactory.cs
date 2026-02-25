using Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Factories;

public class UndyingCreatureFactory : ICreatureFactory
{
    public CreatureTemplate Build()
    {
        const string name = "Berserk";

        ICreature Builder()
        {
            ICreature creature = new BattleCreature(damage: 4, health: 4);

            creature = new UndyingAbility().Apply(creature);

            return creature;
        }

        return new CreatureTemplate(name, Builder);
    }
}
