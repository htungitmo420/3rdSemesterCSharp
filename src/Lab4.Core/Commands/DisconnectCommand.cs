namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

// disconnect
public class DisconnectCommand : ICommand
{
    private readonly CommandContext _context;

    public DisconnectCommand(CommandContext context)
    {
        _context = context;
    }

    public void Execute()
    {
        _context.EnsureConnected();
        _context.Reset();
    }
}
