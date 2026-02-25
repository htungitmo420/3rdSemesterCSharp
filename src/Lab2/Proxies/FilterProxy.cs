using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Proxies;

public class FilterProxy : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly ImportanceLevel _minLvl;
    private readonly IOutput _output;

    public FilterProxy(IRecipient recipient, ImportanceLevel minLvl, IOutput output)
    {
        _recipient = recipient ?? throw new ArgumentNullException(nameof(recipient));
        _output = output ?? throw new ArgumentNullException(nameof(output));
        _minLvl = minLvl;
    }

    public void Receive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        if (message.ImportanceLvl < _minLvl)
        {
            _output.Write($"[FILTER] Message \"{message.Header}\" skipped ({message.ImportanceLvl} < {_minLvl}).");
            return;
        }

        _recipient.Receive(message);
    }
}
