namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Nodes;

public abstract class Node
{
    public string Name { get; }

    public string FullPath { get; }

    protected Node(string name, string fullPath)
    {
        Name = name;
        FullPath = fullPath;
    }

    public virtual IEnumerable<Node> GetChildren() => Enumerable.Empty<Node>();

    public virtual bool IsDirectory => false;
}
