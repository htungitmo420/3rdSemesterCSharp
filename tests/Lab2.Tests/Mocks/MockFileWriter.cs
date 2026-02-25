using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mocks;

public class MockFileWriter : IFileWriter
{
    public bool Called { get; private set; }

    public string? LastContent { get; private set; }

    public void WriteToFile(string path, string content)
    {
        Called = true;
        LastContent = content;
    }
}
