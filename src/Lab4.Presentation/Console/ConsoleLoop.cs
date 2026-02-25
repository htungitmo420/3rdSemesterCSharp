using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;

public class ConsoleLoop
{
    private readonly ConsoleReader _inputReader;

    private readonly ConsoleCommandParser _commandParser;

    private readonly ConsolePrinter _printer;

    private readonly ConsoleErrorHandler _errorHanlder;

    private readonly CommandContext _context;

    public ConsoleLoop()
    {
        _context = new CommandContext();
        _inputReader = new ConsoleReader();
        _commandParser = new ConsoleCommandParser(_context);
        _printer = new ConsolePrinter();
        _errorHanlder = new ConsoleErrorHandler();
    }

    public void Run()
    {
        _printer.PrintWelcome();

        while (true)
        {
            try
            {
                _printer.PrintPrompt(_context);

                string? input = _inputReader.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    _printer.PrintGoodbye();
                    break;
                }

                ICommand command = _commandParser.Parse(input);
                command.Execute();
            }
            catch (Exception ex)
            {
                _errorHanlder.Handle(ex);
            }
        }
    }
}
