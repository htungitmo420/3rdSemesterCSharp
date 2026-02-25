using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Notifications;

public class TextNotification : INotification
{
    private readonly string _notificationText;
    private readonly IOutput _output;

    public TextNotification(string notificationText, IOutput output)
    {
        _notificationText = notificationText ?? throw new ArgumentNullException(nameof(notificationText));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void Notify(string message)
    {
        _output.Write($"[TEXT NOTIFICATION] {_notificationText} (Triggered by: \"{message}\").");
    }
}
