using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

// file rename [Path] [Name]
public class FileRenameCommand : ICommand
{
    private readonly CommandContext _context;

    private readonly string _path;

    private readonly string _newName;

    public FileRenameCommand(CommandContext context, string path, string newName)
    {
        _context = context;
        _path = path;
        _newName = newName;
    }

    public void Execute()
    {
        _context.EnsureConnected();

        if (_newName.Contains('/', StringComparison.Ordinal) || _newName.Contains('\\', StringComparison.Ordinal))
            throw new ArgumentException("New name must not contain path separators.", nameof(_newName));

        IFileSystem fs = _context.FileSystem
        ?? throw new InvalidOperationException("File system is not available; ensure the context is connected.");

        string resolvedPath = fs.ResolvePath(_context.LocalPath, _path);

        if (!fs.FileExists(resolvedPath))
            throw new FileNotFoundException($"File not found: {_path}");

        fs.RenameFile(resolvedPath, _newName);
    }
}
