using Itmo.ObjectOrientedProgramming.Lab4.Core.Display;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

// file show [Path] {-m Mode}
public class FileShowCommand : ICommand
{
    private readonly CommandContext _context;

    private readonly string _path;

    private readonly IFileDisplayStrategy _displayStrategy;

    public FileShowCommand(CommandContext context, string path, IFileDisplayStrategy? displayStrategy = null)
    {
        _context = context;
        _path = path;
        _displayStrategy = displayStrategy ?? throw new ArgumentNullException(nameof(displayStrategy));
    }

    public void Execute()
    {
        _context.EnsureConnected();

        IFileSystem fs = _context.FileSystem
        ?? throw new InvalidOperationException("File system is not available; ensure the context is connected.");

        string resolvedPath = fs.ResolvePath(_context.LocalPath, _path);

        if (!fs.FileExists(resolvedPath))
            throw new FileNotFoundException($"File not found: {_path}");

        string content = fs.ReadFile(resolvedPath);
        _displayStrategy.Display(content);
    }
}
