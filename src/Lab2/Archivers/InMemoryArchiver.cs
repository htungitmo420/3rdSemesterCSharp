using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class InMemoryArchiver : IArchiver
{
    private readonly List<Message> _cache;

    public InMemoryArchiver()
    {
        _cache = new List<Message>();
    }

    public int StoredCount => _cache.Count;

    public IReadOnlyList<Message> StoredMessages => _cache.AsReadOnly();

    public void Archive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        _cache.Add(message);
    }

    public bool Contain(Message message)
    {
        return _cache.Contains(message);
    }

    public void Clear()
    {
        _cache.Clear();
    }
}