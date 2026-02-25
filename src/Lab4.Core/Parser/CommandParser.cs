namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class CommandParser : BaseParser
{
    protected override bool CanParse(string[] args, ParseContext context)
    {
        return args.Length > 0 && string.IsNullOrEmpty(context.CommandName);
    }

    protected override void DoParse(string[] args, ParseContext context)
    {
        context.CommandName = args[0].ToLowerInvariant();

        if (args.Length > 1
            && !args[1].StartsWith('-')
            && (context.CommandName == "tree" || context.CommandName == "file"))
        {
            context.SubCommand = args[1].ToLowerInvariant();
        }
    }
}
