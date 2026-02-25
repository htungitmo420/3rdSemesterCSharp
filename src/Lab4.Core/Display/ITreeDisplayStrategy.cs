using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Nodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Display;

public interface ITreeDisplayStrategy
{
    void Display(Node root);
}
