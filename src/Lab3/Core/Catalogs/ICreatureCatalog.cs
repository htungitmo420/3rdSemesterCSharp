using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;

public interface ICreatureCatalog
{
    void Register(string key, CreatureTemplate creatureTemplate);

    bool Contains(string key);

    ICreature Create(string key);

    IEnumerable<string> Keys { get; }
}
