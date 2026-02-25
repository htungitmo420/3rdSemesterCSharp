using Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Factories;

public class DoppelCreatureFactory : ICreatureFactory
{
    public CreatureTemplate Build()
    {
        const string name = "Doppelganger";

        ICreature Builder()
        {
            ICreature creature = new BattleCreature(damage: 1, health: 1);

            creature = new DoppelgangerAbility().Apply(creature);

            return creature;
        }

        return new CreatureTemplate(name, Builder);
    }
}
