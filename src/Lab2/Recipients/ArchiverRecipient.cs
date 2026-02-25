using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class ArchiverRecipient : IRecipient
{
    private readonly IArchiver _archiver;
    private readonly IOutput _output;

    public ArchiverRecipient(IArchiver archiver, IOutput output)
    {
        _archiver = archiver ?? throw new ArgumentNullException(nameof(archiver));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void Receive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        _output.Write($"[ARCHIVER RECIPIENT] Archiving message: \"{message.Header}\".");
        _archiver.Archive(message);
    }
}
