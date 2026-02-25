using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

public interface IRecipient
{
    void Receive(Message message);
}
