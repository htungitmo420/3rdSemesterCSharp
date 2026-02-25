namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;

public class UserMessage
{
    public Message Message { get; }

    public MessageStatus Status { get; private set; }

    public UserMessage(Message message)
    {
        Message = message;
        Status = MessageStatus.Unread;
    }

    public void MarkAsRead()
    {
        if (Status == MessageStatus.Read)
            throw new InvalidOperationException("This message has already been marked as read.");

        Status = MessageStatus.Read;
    }
}
