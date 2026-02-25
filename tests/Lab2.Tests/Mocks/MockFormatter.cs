using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mocks;

public class MockFormatter : IMessageFormatter
{
    public bool Called { get; private set; }

    public Message? LastMessage { get; private set; }

    public string Format(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        Called = true;
        LastMessage = message;
        return $"# {message.Header}\n\n" +
               $"**Importance:** {message.ImportanceLvl}\n\n" +
               $"{message.Body}\n";
    }
}
