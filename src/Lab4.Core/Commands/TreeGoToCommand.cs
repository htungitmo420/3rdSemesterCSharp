using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

// tree goto [Path]
public class TreeGoToCommand : ICommand
{
    private readonly CommandContext _context;

    private readonly string _path;

    public TreeGoToCommand(CommandContext context, string path)
    {
        _context = context;
        _path = path;
    }

    public void Execute()
    {
        _context.EnsureConnected();

        IFileSystem fs = _context.FileSystem
        ?? throw new InvalidOperationException("File system is not available.");

        string realPath = fs.ResolvePath(_context.LocalPath, _path);

        if (!fs.DirectoryExists(realPath))
            throw new DirectoryNotFoundException($"Directory not found: {_path}");

        _context.LocalPath = UnixPath.IsAbsolute(_path)
            ? PathUtils.NormalizeUnixPath(_path)
            : PathUtils.NormalizeUnixPath(UnixPath.Combine(_context.LocalPath, _path));
    }
}
