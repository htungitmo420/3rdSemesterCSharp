using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;

public class ConsolePrinter
{
    public void PrintWelcome()
    {
        System.Console.WriteLine("--- File Manager ---");
        System.Console.WriteLine("Type 'exit' to quit.");
        System.Console.WriteLine();
    }

    public void PrintGoodbye()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("Goodbye!");
    }

    public void PrintPrompt(CommandContext context)
    {
        if (context.IsConnected)
        {
            string fullPath = Path.Combine(context.RootPath ?? string.Empty, context.LocalPath.TrimStart('/'));
            System.Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.Write($"[{fullPath}] > ");
            System.Console.ResetColor();
        }
        else
        {
            System.Console.Write("[Not connected] > ");
        }
    }

    public void PrintInfo(string message)
    {
        System.Console.WriteLine(message);
    }
}
