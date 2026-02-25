using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

// file delete [Path]
public class FileDeleteCommand : ICommand
{
    private readonly CommandContext _context;

    private readonly string _path;

    public FileDeleteCommand(CommandContext context, string path)
    {
        _context = context;
        _path = path;
    }

    public void Execute()
    {
        _context.EnsureConnected();

        IFileSystem fs = _context.FileSystem
        ?? throw new InvalidOperationException("File system is not available; ensure the context is connected.");

        string resolvedPath = fs.ResolvePath(_context.LocalPath, _path);

        if (!fs.FileExists(resolvedPath))
            throw new FileNotFoundException($"File not found: {_path}");

        fs.DeleteFile(resolvedPath);
    }
}
