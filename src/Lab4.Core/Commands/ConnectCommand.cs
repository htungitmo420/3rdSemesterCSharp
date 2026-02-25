using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

// connect [Address] [-m Mode]
public class ConnectCommand : ICommand
{
    private readonly CommandContext _context;

    private readonly string _address;

    private readonly string _mode;

    // local is used by default
    public ConnectCommand(CommandContext context, string address, string mode = "local")
    {
        _context = context;
        _address = address;
        _mode = mode;
    }

    public void Execute()
    {
        if (_context.IsConnected)
            throw new InvalidOperationException("Already connected!");

        IFileSystem fs = FileSystemFactory.Create(_mode);
        fs.Connect(_address);

        _context.FileSystem = fs;
        _context.RootPath = _address;
        _context.LocalPath = "/";
    }
}
