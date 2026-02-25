namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class ModeParser : BaseParser
{
    protected override bool CanParse(string[] args, ParseContext context)
    {
        return Array.IndexOf(args, "-m") >= 0;
    }

    protected override void DoParse(string[] args, ParseContext context)
    {
        int index = Array.IndexOf(args, "-m");

        if (index < 0 || index + 1 >= args.Length)
            throw new ArgumentException("Flag -m requires a value.");

        string mode = args[index + 1];

        if (mode.StartsWith('-'))
            throw new ArgumentException("Flag -m requires a value.");

        context.Flags["m"] = mode;
    }
}
