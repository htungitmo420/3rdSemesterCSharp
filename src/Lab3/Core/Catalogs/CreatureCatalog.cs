using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;

public class CreatureCatalog : ICreatureCatalog
{
    private readonly Dictionary<string, CreatureTemplate> _templates =
        new(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<string> Keys => _templates.Keys;

    public void Register(string key, CreatureTemplate creatureTemplate)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key must not be empty.", nameof(key));

        _templates[key] = creatureTemplate ?? throw new ArgumentNullException(nameof(creatureTemplate));
    }

    public bool Contains(string key)
    {
        return !string.IsNullOrWhiteSpace(key) && _templates.ContainsKey(key);
    }

    public ICreature Create(string key)
    {
        if (!_templates.TryGetValue(key, out CreatureTemplate? templates))
            throw new KeyNotFoundException($"Creature template [{key}] not found in catalog.");

        return templates.Create();
    }
}
