namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Display;

public class ConsoleFileDisplayStrategy : IFileDisplayStrategy
{
    public void Display(string content)
    {
        Console.WriteLine(content);
    }
}
