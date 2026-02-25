namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class ParserBuilder
{
    private readonly List<IArgumentParser> _parsers = new();

    public static IArgumentParser BuildDefault()
    {
        return new ParserBuilder()
        .AddParser(new CommandParser())
        .AddParser(new ModeParser())
        .AddParser(new DepthParser())
        .AddParser(new PathParser())
        .Build();
    }

    public ParserBuilder AddParser(IArgumentParser parser)
    {
        _parsers.Add(parser);
        return this;
    }

    public IArgumentParser Build()
    {
        if (_parsers.Count == 0)
            throw new InvalidOperationException("Parser builder must have at least one parser.");

        for (int i = 0; i < _parsers.Count - 1; i++)
        {
            _parsers[i].SetNext = _parsers[i + 1];
        }

        return _parsers[0];
    }
}
