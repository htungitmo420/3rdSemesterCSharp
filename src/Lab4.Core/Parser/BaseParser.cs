namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public abstract class BaseParser : IArgumentParser
{
    public IArgumentParser? SetNext { get; set; }

    public void Parse(string[] args, ParseContext context)
    {
        if (CanParse(args, context))
        {
            DoParse(args, context);
        }

        SetNext?.Parse(args, context);
    }

    protected abstract bool CanParse(string[] args, ParseContext context);

    protected abstract void DoParse(string[] args, ParseContext context);
}
