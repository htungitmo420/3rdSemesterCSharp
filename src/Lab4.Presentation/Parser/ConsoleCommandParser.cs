using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

public class ConsoleCommandParser
{
    private readonly IArgumentParser _argument;

    private readonly CommandFactory _commandFactory;

    public ConsoleCommandParser(CommandContext context)
    {
        _argument = ParserBuilder.BuildDefault();
        _commandFactory = new CommandFactory(context);
    }

    public ICommand Parse(string input)
    {
        string[] parameters = SplitParameters.Split(input);

        var parseContext = new ParseContext();
        _argument.Parse(parameters, parseContext);

        return _commandFactory.CreateCommand(parseContext);
    }
}
