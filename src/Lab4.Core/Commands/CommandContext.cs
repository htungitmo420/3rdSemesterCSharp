using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class CommandContext
{
    public IFileSystem? FileSystem { get; set; }

    public string? RootPath { get; set; }

    public string LocalPath { get; set; } = "/";

    public bool IsConnected => FileSystem != null;

    public void EnsureConnected()
    {
        if (!IsConnected)
            throw new InvalidOperationException("Not connected to any filesystem. Use 'connect' command first");
    }

    public void Reset()
    {
        FileSystem = null;
        RootPath = null;
        LocalPath = "/";
    }
}
