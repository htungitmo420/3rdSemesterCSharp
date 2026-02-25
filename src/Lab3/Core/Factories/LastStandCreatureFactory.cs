using Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Factories;

public class LastStandCreatureFactory : ICreatureFactory
{
    public CreatureTemplate Build()
    {
        const string name = "Fighter";

        ICreature Builder()
        {
            ICreature creature = new BattleCreature(damage: 1, health: 6);

            creature = new LastStandAbility().Apply(creature);

            return creature;
        }

        return new CreatureTemplate(name, Builder);
    }
}
