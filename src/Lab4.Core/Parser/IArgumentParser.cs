namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public interface IArgumentParser
{
    IArgumentParser? SetNext { get; set; }

    void Parse(string[] args, ParseContext context);
}
