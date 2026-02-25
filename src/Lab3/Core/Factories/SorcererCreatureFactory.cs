using Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Factories;

public class SorcererCreatureFactory : ICreatureFactory
{
    public CreatureTemplate Build()
    {
        const string name = "AncientMage";

        ICreature Builder()
        {
            ICreature creature = new BattleCreature(damage: 5, health: 2);

            creature = new SorcererAbility().Apply(creature);

            return creature;
        }

        return new CreatureTemplate(name, Builder);
    }
}
