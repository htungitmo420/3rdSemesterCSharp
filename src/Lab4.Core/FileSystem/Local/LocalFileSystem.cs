using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Nodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Local;

public class LocalFileSystem : IFileSystem
{
    private LocalPathResolver? _resolver;

    public void Connect(string rootPath)
    {
        if (!Directory.Exists(rootPath))
            throw new DirectoryNotFoundException(rootPath);

        _resolver = new LocalPathResolver(rootPath);
    }

    public string ResolvePath(string current, string input)
    {
        if (_resolver == null)
            throw new InvalidOperationException("Filesystem is not connected");

        return _resolver.Resolve(current, input);
    }

    public void CopyFile(string src, string toDir)
    {
        File.Copy(src, Path.Combine(toDir, Path.GetFileName(src)), overwrite: false);
    }

    public void DeleteFile(string path)
    {
        File.Delete(path);
    }

    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    public bool FileExists(string path)
    {
        return File.Exists(path);
    }

    public void MoveFile(string src, string toDir)
    {
        File.Move(src, Path.Combine(toDir, Path.GetFileName(src)), overwrite: false);
    }

    public string ReadFile(string path)
    {
        return File.ReadAllText(path);
    }

    public void RenameFile(string path, string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("New file name cannot be empty!");

        if (newName.Contains('/', StringComparison.Ordinal) || newName.Contains('\\', StringComparison.Ordinal))
            throw new ArgumentException("New file name must not contain path separators!");

        string? directory = Path.GetDirectoryName(path);
        string newPath = Path.Combine(directory ?? string.Empty, newName);

        File.Move(path, newPath);
    }

    public Node BuildFileTree(string path, int depth)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(depth);

        string name = Path.GetFileName(path);
        if (string.IsNullOrEmpty(name))
            name = path;

        if (FileExists(path))
            return new FileNode(name, path);

        var dir = new DirectoryNode(name, path);

        if (depth == 0)
            return dir;

        foreach (string d in Directory.GetDirectories(path))
        {
            dir.AddChild(BuildFileTree(d, depth - 1));
        }

        foreach (string f in Directory.GetFiles(path))
        {
            dir.AddChild(BuildFileTree(f, depth - 1));
        }

        return dir;
    }
}