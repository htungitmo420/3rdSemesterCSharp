using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;

public class CreatureTemplate
{
    public string Name { get; }

    private readonly Func<ICreature> _builder;

    public CreatureTemplate(string name, Func<ICreature> builder)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        _builder = builder ?? throw new ArgumentNullException(nameof(builder));
    }

    public ICreature Create()
    {
        return _builder();
    }
}
