using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Nodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Display;

public class ConsoleTreeDisplayStrategy : ITreeDisplayStrategy
{
    private readonly TreeDisplayOptions _options;

    public ConsoleTreeDisplayStrategy(TreeDisplayOptions? options = null)
    {
        _options = options ?? new TreeDisplayOptions();
    }

    public void Display(Node root)
    {
        // Root
        string icon = root.IsDirectory ? _options.DirectoryPrefix : _options.FilePrefix;
        Console.WriteLine($"{icon}{root.Name}");

        // Children
        var children = root.GetChildren().ToList();
        for (int i = 0; i < children.Count; i++)
        {
            bool isLast = i == children.Count - 1;
            PrintNode(children[i], string.Empty, isLast);
        }
    }

    private void PrintNode(Node node, string prefix, bool isLast)
    {
        // Current node with tree structure
        string connector = isLast ? _options.LastBranch : _options.Branch;
        string icon = node.IsDirectory ? _options.DirectoryPrefix : _options.FilePrefix;
        Console.WriteLine($"{prefix}{connector}{icon}{node.Name}");

        var children = node.GetChildren().ToList();
        if (children.Count == 0) return;

        string childPrefix = prefix + (isLast ? _options.Indent : _options.Vertical);

        // Print children recursively
        for (int i = 0; i < children.Count; i++)
        {
            bool isLastChild = i == children.Count - 1;
            PrintNode(children[i], childPrefix, isLastChild);
        }
    }
}