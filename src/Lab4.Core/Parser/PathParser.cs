namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class PathParser : BaseParser
{
    protected override bool CanParse(string[] args, ParseContext context)
    {
        return args.Length > 0;
    }

    protected override void DoParse(string[] args, ParseContext context)
    {
        // Skip command name
        int startIdx = 1;

        // Skip subcommand
        if (!string.IsNullOrEmpty(context.SubCommand))
            startIdx = 2;

        for (int i = startIdx; i < args.Length; i++)
        {
            string arg = args[i];

            if (arg.StartsWith('-'))
            {
                i++;
                continue;
            }

            if (i > 0 && args[i - 1].StartsWith('-'))
            {
                continue;
            }

            context.PositionArgs.Add(arg);
        }
    }
}
