using Itmo.ObjectOrientedProgramming.Lab4.Core.Display;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Nodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

// tree list {-d depth}
public class TreeListCommand : ICommand
{
    private readonly CommandContext _context;
    private readonly int _depth;
    private readonly ITreeDisplayStrategy _displayStrategy;

    public TreeListCommand(CommandContext context, int depth, ITreeDisplayStrategy? displayStrategy = null)
    {
        _context = context;
        _depth = depth;
        _displayStrategy = displayStrategy ?? throw new ArgumentNullException(nameof(displayStrategy));
    }

    public void Execute()
    {
        _context.EnsureConnected();

        IFileSystem fs = _context.FileSystem ??
        throw new InvalidOperationException("File system is not available; ensure the context is connected.");

        string currentPath = fs.ResolvePath(_context.LocalPath, ".");

        if (!fs.DirectoryExists(currentPath))
            throw new DirectoryNotFoundException($"Current directory not found: {_context.LocalPath}");

        Node tree = fs.BuildFileTree(currentPath, _depth);
        _displayStrategy.Display(tree);
    }
}