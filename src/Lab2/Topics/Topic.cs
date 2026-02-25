using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topics;

public class Topic
{
    public string Name { get; }

    private readonly List<IRecipient> _subscribers = new();

    private readonly IOutput _output;

    public Topic(string name, IOutput output)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name), "Topic name cannot be empty.");

        Name = name;
        _output = output;
    }

    public void Subscribe(IRecipient recipient)
    {
        if (recipient == null)
            ArgumentNullException.ThrowIfNull(recipient);

        _subscribers.Add(recipient);
    }

    public void Unsubscribe(IRecipient recipient)
    {
        _subscribers.Remove(recipient);
    }

    public IReadOnlyList<IRecipient> Subscribers => _subscribers.AsReadOnly();

    public void Send(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        _output.Write($"[TOPIC: {Name}] Publishing message \"{message.Header}\" to {_subscribers.Count} recipients.");

        foreach (IRecipient subscriber in _subscribers)
        {
            subscriber.Receive(message);
        }
    }
}
