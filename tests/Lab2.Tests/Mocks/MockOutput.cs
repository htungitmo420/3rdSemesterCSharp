using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;
using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mocks;

public class MockOutput : IOutput
{
    public Collection<string> Logs { get; } = new Collection<string>();

    public void Write(string message)
    {
        Logs.Add(message);
    }
}
