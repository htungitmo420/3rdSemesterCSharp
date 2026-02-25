namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;

public class ConsoleErrorHandler
{
    public void Handle(Exception ex)
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.Write("Error: ");
        System.Console.ResetColor();
        System.Console.WriteLine(ex.Message);
    }
}
