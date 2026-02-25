namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Local;

public class LocalPathResolver
{
    private readonly string _root;

    public LocalPathResolver(string root)
    {
        if (string.IsNullOrWhiteSpace(root))
            throw new ArgumentException("Root path must not empty.");

        _root = Path.GetFullPath(root);
    }

    public string Resolve(string current, string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return ToWindowsPath(current);

        // Handle absolute Unix path (starts with /)
        if (input.StartsWith('/'))
        {
            // Absolute from root: /MyFolder -> E:\TestPlace\MyFolder
            string relativePart = input.TrimStart('/').Replace('/', '\\');
            string resolved = Path.Combine(_root, relativePart);
            return ValidateAndReturn(resolved);
        }

        // Handle relative path
        string currentWindows = ToWindowsPath(current);
        string combined = Path.Combine(currentWindows, input);
        string normalized = Path.GetFullPath(combined);

        return ValidateAndReturn(normalized);
    }

    private string ToWindowsPath(string unixPath)
    {
        string relativePart = unixPath.TrimStart('/').Replace('/', '\\');
        return Path.Combine(_root, relativePart);
    }

    private string ValidateAndReturn(string path)
    {
        string normalized = Path.GetFullPath(path);

        if (!normalized.StartsWith(_root, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Path escapes the connection root.");

        return normalized;
    }
}