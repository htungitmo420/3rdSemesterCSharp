using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class NotificationRecipient : IRecipient
{
    private readonly INotification _notification;

    private readonly string[] _keywords;
    private readonly IOutput _output;

    public NotificationRecipient(INotification notification, IOutput output, params string[] keyword)
    {
        _notification = notification ?? throw new ArgumentNullException(nameof(notification));
        _output = output ?? throw new ArgumentNullException(nameof(output));
        _keywords = keyword ?? throw new ArgumentNullException(nameof(keyword));
    }

    public void Receive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        bool containKeyword = _keywords.Any(kw =>
        message.Header.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
        message.Body.Contains(kw, StringComparison.OrdinalIgnoreCase));

        if (containKeyword)
        {
            _output.Write($"[NOTIFY] Triggering {_notification.GetType().Name} for keyword: {_keywords}.");
            _notification.Notify(message.Header);
        }
    }
}
