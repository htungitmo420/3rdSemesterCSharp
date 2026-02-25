using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class TestHelper
{
    public CommandContext Context { get; }

    private readonly CommandFactory _factory;

    private readonly IArgumentParser _parser;

    public TestHelper()
    {
        Context = new CommandContext();
        _factory = new CommandFactory(Context);
        _parser = ParserBuilder.BuildDefault();
    }

    public ICommand ParseCommand(string input)
    {
        string[] parameters = SplitParameters.Split(input);
        var parseContext = new ParseContext();
        _parser.Parse(parameters, parseContext);
        return _factory.CreateCommand(parseContext);
    }

    public ParseContext ParseInput(string input)
    {
        string[] parameters = SplitParameters.Split(input);
        var parseContext = new ParseContext();
        _parser.Parse(parameters, parseContext);
        return parseContext;
    }

    public string[] ParameterInput(string input)
    {
        return SplitParameters.Split(input);
    }
}
