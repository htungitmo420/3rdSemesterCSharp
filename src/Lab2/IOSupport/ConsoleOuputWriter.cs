namespace Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

public class ConsoleOuputWriter : IOutput
{
    public void Write(string message)
    {
        Console.WriteLine(message);
    }
}
