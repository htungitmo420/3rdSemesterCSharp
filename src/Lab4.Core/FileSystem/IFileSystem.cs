using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Nodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IFileSystem
{
    void Connect(string rootPath);

    string ResolvePath(string current, string input);

    bool FileExists(string path);

    bool DirectoryExists(string path);

    string ReadFile(string path);

    void MoveFile(string src, string toDir);

    void CopyFile(string src, string toDir);

    void DeleteFile(string path);

    void RenameFile(string path, string newName);

    Node BuildFileTree(string path, int depth);
}
