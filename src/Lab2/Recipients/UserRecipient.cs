using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class UserRecipient : IRecipient
{
    private readonly IOutput _output;
    private readonly User _user;

    public UserRecipient(User user, IOutput output)
    {
        _user = user ?? throw new ArgumentNullException(nameof(user));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public string Name => _user.Name;

    public void Receive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        _user.Receive(message);
        _output.Write($"{_user.Name} received message: {message.Header}.");
    }
}
