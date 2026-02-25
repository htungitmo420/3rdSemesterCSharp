namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Display;

public class TreeDisplayOptions
{
    public string DirectoryPrefix { get; init; } = "[D] ";

    public string FilePrefix { get; init; } = "[F] ";

    public string Indent { get; init; } = "    ";

    public string Branch { get; init; } = "├── ";

    public string LastBranch { get; init; } = "└── ";

    public string Vertical { get; init; } = "│   ";
}
