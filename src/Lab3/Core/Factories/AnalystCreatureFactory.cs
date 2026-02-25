using Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Factories;

public class AnalystCreatureFactory : ICreatureFactory
{
    public CreatureTemplate Build()
    {
        const string name = "RageBeast";

        ICreature Builder()
        {
            ICreature creature = new BattleCreature(damage: 2, health: 4);

            creature = new AnalystAbility().Apply(creature);

            return creature;
        }

        return new CreatureTemplate(name, Builder);
    }
}
