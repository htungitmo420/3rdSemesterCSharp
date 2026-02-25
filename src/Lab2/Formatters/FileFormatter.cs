using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class FileFormatter : IMessageFormatter
{
    public string Format(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        return $"# {message.Header}\n\n" +
               $"**Importance:** {message.ImportanceLvl}\n\n" +
               $"{message.Body}\n";
    }
}
