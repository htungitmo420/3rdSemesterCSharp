using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class ConsoleFormatter : IMessageFormatter
{
    public string Format(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        return $"[HEADER] {message.Header}\n" +
               $"[IMPORTANCE] {message.ImportanceLvl}\n" +
               $"[BODY] {message.Body}";
    }
}
