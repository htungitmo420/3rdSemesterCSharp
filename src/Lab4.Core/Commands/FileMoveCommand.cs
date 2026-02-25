using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

// file move [SourcePath] [DestinationPath]
public class FileMoveCommand : ICommand
{
    private readonly CommandContext _context;

    private readonly string _sourcePath;

    private readonly string _destinationPath;

    public FileMoveCommand(CommandContext context, string sourcePath, string destinationPath)
    {
        _context = context;
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
    }

    public void Execute()
    {
        _context.EnsureConnected();

        IFileSystem fs = _context.FileSystem
        ?? throw new InvalidOperationException("File system is not available; ensure the context is connected.");

        string resolvedSource = fs.ResolvePath(_context.LocalPath, _sourcePath);
        string resolvedDest = fs.ResolvePath(_context.LocalPath, _destinationPath);

        if (!fs.FileExists(resolvedSource))
            throw new FileNotFoundException($"Source file not found: {_sourcePath}");

        if (!fs.DirectoryExists(resolvedDest))
            throw new DirectoryNotFoundException($"Destination directory not found: {_destinationPath}");

        fs.MoveFile(resolvedSource, resolvedDest);
    }
}
