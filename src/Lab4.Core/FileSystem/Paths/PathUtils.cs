namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Paths;

public static class PathUtils
{
    public static string NormalizeUnixPath(string path)
    {
        string[] parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var stack = new Stack<string>();

        foreach (string part in parts)
        {
            switch (part)
            {
                case ".":
                    break;
                case ".." when stack.Count > 0:
                    stack.Pop();
                    break;
                case "..":
                    break;
                default:
                    stack.Push(part);
                    break;
            }
        }

        return "/" + string.Join("/", stack.Reverse());
    }
}
