using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Display;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

public class CommandFactory
{
    private readonly CommandContext _context;

    public CommandFactory(CommandContext context)
    {
        _context = context;
    }

    public ICommand CreateCommand(ParseContext parse)
    {
        string cmd = parse.CommandName ?? throw new ArgumentException("Command name required");
        string? subcmd = parse.SubCommand;

        return (cmd, subcmd) switch
        {
            ("connect", null) => CreateConnectCommand(parse),
            ("disconnect", null) => new DisconnectCommand(_context),
            ("tree", "goto") => CreateTreeGoToCommand(parse),
            ("tree", "list") => CreateTreeListCommand(parse),
            ("file", "show") => CreateFileShowCommand(parse),
            ("file", "move") => CreateFileMoveCommand(parse),
            ("file", "copy") => CreateFileCopyCommand(parse),
            ("file", "delete") => CreateFileDeleteCommand(parse),
            ("file", "rename") => CreateFileRenameCommand(parse),
            _ => throw new NotSupportedException($"Unknown command: {cmd} {subcmd}"),
        };
    }

    private static void RequireArgs(ParseContext parse, int count, string usage)
    {
        if (parse.PositionArgs.Count < count)
            throw new ArgumentException($"Usage: {usage}");
    }

    private ConnectCommand CreateConnectCommand(ParseContext parse)
    {
        RequireArgs(parse, 1, "connect [Address] [-m Mode]");
        return new ConnectCommand(_context, parse.PositionArgs[0], parse.GetFlag("m") ?? "local");
    }

    private TreeGoToCommand CreateTreeGoToCommand(ParseContext parse)
    {
        RequireArgs(parse, 1, "tree goto [Path]");
        return new TreeGoToCommand(_context, parse.PositionArgs[0]);
    }

    private TreeListCommand CreateTreeListCommand(ParseContext parse)
    {
        string? depthStr = parse.GetFlag("d")
            ?? throw new ArgumentException("Usage: tree list -d [Depth]");

        if (!int.TryParse(depthStr, out int depth) || depth < 0)
            throw new ArgumentException("Depth must be non-negative integer");

        return new TreeListCommand(_context, depth, new ConsoleTreeDisplayStrategy());
    }

    private FileShowCommand CreateFileShowCommand(ParseContext parse)
    {
        RequireArgs(parse, 1, "file show [Path] -m [Mode]");

        string? mode = parse.GetFlag("m");
        if (mode?.ToLowerInvariant() != "console")
            throw new NotSupportedException("Only 'console' mode is supported");

        return new FileShowCommand(_context, parse.PositionArgs[0], new ConsoleFileDisplayStrategy());
    }

    private FileMoveCommand CreateFileMoveCommand(ParseContext parse)
    {
        RequireArgs(parse, 2, "file move [Source] [Destination]");
        return new FileMoveCommand(_context, parse.PositionArgs[0], parse.PositionArgs[1]);
    }

    private FileCopyCommand CreateFileCopyCommand(ParseContext parse)
    {
        RequireArgs(parse, 2, "file copy [Source] [Destination]");
        return new FileCopyCommand(_context, parse.PositionArgs[0], parse.PositionArgs[1]);
    }

    private FileDeleteCommand CreateFileDeleteCommand(ParseContext parse)
    {
        RequireArgs(parse, 1, "file delete [Path]");
        return new FileDeleteCommand(_context, parse.PositionArgs[0]);
    }

    private FileRenameCommand CreateFileRenameCommand(ParseContext parse)
    {
        RequireArgs(parse, 2, "file rename [Path] [Name]");
        return new FileRenameCommand(_context, parse.PositionArgs[0], parse.PositionArgs[1]);
    }
}