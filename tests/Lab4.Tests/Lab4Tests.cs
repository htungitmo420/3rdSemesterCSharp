using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class Lab4Tests
{
    private readonly TestHelper _helper = new();

    [Fact]
    public void ParseConnectCommand()
    {
        string input = "connect /tmp/test";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<ConnectCommand>(command);
    }

    [Fact]
    public void ParseConnectWithAddressAndMode()
    {
        string input = "connect /tmp/test -m local";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<ConnectCommand>(command);
    }

    [Fact]
    public void ParseDisconnectCommand()
    {
        string input = "disconnect";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<DisconnectCommand>(command);
    }

    [Fact]
    public void ParseTreeListWithDepthCommand()
    {
        string input = "tree list -d 3";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<TreeListCommand>(command);
    }

    [Fact]
    public void ParseTreeGoToWithPathCommand()
    {
        string input = "tree goto Folder1";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<TreeGoToCommand>(command);
    }

    [Fact]
    public void ParseFileShow_WithPathAndMode_CreatesFileShowCommand()
    {
        string input = "file show test.txt -m console";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<FileShowCommand>(command);
    }

    [Fact]
    public void ParseFileCopyCommand()
    {
        string input = "file copy source.txt dest.txt";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<FileCopyCommand>(command);
    }

    [Fact]
    public void ParseFileMoveCommand()
    {
        string input = "file move source.txt dest.txt";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<FileMoveCommand>(command);
    }

    [Fact]
    public void ParseFileDeleteCommand()
    {
        string input = "file delete test.txt";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<FileDeleteCommand>(command);
    }

    [Fact]
    public void ParseFileRenameCommand()
    {
        string input = "file rename old.txt new.txt";
        ICommand command = _helper.ParseCommand(input);
        Assert.IsType<FileRenameCommand>(command);
    }

    [Fact]
    public void ParseConnectThrowsException()
    {
        string input = "connect";
        Assert.Throws<ArgumentException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseTreeListThrowsException()
    {
        string input = "tree list";
        Assert.Throws<ArgumentException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseTreeGoToThrowsException()
    {
        string input = "tree goto";
        Assert.Throws<ArgumentException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseFileShow_WithInvalidMode_ThrowsNotSupportedException()
    {
        string input = "file show test.txt -m json";
        Assert.Throws<NotSupportedException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseFileCopyThrowsException()
    {
        string input = "file copy source.txt";
        Assert.Throws<ArgumentException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseFileMoveThrowsException()
    {
        string input = "file move source.txt";
        Assert.Throws<ArgumentException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseFileDeleteThrowsException()
    {
        string input = "file delete";
        Assert.Throws<ArgumentException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseUnknownCommandThrowsException()
    {
        string input = "hello world";
        Assert.Throws<NotSupportedException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseTreeListWithInvalidDepth()
    {
        string input = "tree list -d abc";
        Assert.Throws<ArgumentException>(() => _helper.ParseCommand(input));
    }

    [Fact]
    public void ParseTreeListWithNegativeDepth()
    {
        string input = "tree list -d -1";
        Assert.Throws<ArgumentException>(() => _helper.ParseCommand(input));
    }
}