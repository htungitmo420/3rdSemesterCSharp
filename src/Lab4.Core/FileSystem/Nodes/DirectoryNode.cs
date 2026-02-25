namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Nodes;

public class DirectoryNode : Node
{
    private readonly List<Node> _children = new();

    public DirectoryNode(string name, string fullPath) : base(name, fullPath)
    {
    }

    public override bool IsDirectory => true;

    public void AddChild(Node node)
    {
        _children.Add(node);
    }

    public override IEnumerable<Node> GetChildren()
    {
        return _children;
    }
}
