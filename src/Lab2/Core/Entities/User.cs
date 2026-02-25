namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;

public class User
{
    public string Name { get; }

    private readonly List<UserMessage> _inbox = new();

    public IReadOnlyCollection<UserMessage> Inbox => _inbox.AsReadOnly();

    public User(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be empty.", nameof(name));

        Name = name;
    }

    public void Receive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        var userMessage = new UserMessage(message);
        _inbox.Add(userMessage);
    }

    public void MarkMessageAsRead(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        UserMessage? target = _inbox.FirstOrDefault(m => m.Message == message);
        if (target == null)
            throw new InvalidOperationException("Message not found in user inbox.");

        target.MarkAsRead();
    }

    public IEnumerable<UserMessage> GetUnreadMessage()
    {
        return _inbox.Where(m => m.Status == MessageStatus.Unread);
    }

    public IEnumerable<UserMessage> GetReadMessage()
    {
        return _inbox.Where(m => m.Status == MessageStatus.Read);
    }
}
