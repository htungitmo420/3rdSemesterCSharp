using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class GroupRecipient : IRecipient
{
    public string Name { get; }

    private readonly List<IRecipient> _members = new();
    private readonly IOutput _output;

    public GroupRecipient(string name, IOutput output)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name), "Group name cannot be empty.");

        Name = name;
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void AddRecipient(IRecipient recipient)
    {
        if (recipient == null)
            ArgumentNullException.ThrowIfNull(recipient);

        _members.Add(recipient);
    }

    public void RemoveRecipient(IRecipient recipient)
    {
        _members.Remove(recipient);
    }

    public IReadOnlyList<IRecipient> Recipients => _members.AsReadOnly();

    public void Receive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        _output.Write($"[GROUP: {Name}] Forwarding message \"{message.Header}\" to {_members.Count} recipients.");

        foreach (IRecipient member in _members)
        {
            member.Receive(message);
        }
    }
}