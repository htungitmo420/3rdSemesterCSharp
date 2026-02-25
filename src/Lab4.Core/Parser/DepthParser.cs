namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class DepthParser : BaseParser
{
    protected override bool CanParse(string[] args, ParseContext context)
    {
        return Array.IndexOf(args, "-d") >= 0;
    }

    protected override void DoParse(string[] args, ParseContext context)
    {
        int index = Array.IndexOf(args, "-d");

        if (index < 0 || index + 1 >= args.Length)
            throw new ArgumentException("Flag -d requires a value.");

        string treeDepth = args[index + 1];

        if (treeDepth.StartsWith('-'))
            throw new ArgumentException("Flag -d requires a value.");

        if (!int.TryParse(treeDepth, out int depth) || depth < 0)
            throw new ArgumentException("Flag -d must be a non-negative integer");

        context.Flags["d"] = treeDepth;
    }
}
