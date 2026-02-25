using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Proxies;

public class LoggingProxy : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly IOutput _output;

    public LoggingProxy(IRecipient recipient, IOutput output)
    {
        _recipient = recipient ?? throw new ArgumentNullException(nameof(recipient));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void Receive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        _output.Write($"[LOG] Recipient received message: \"{message.Header}\".");

        _recipient.Receive(message);
    }
}
