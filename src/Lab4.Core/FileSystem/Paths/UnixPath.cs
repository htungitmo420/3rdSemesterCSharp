namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Paths;

public static class UnixPath
{
    public static bool IsAbsolute(string path)
    {
        return path.StartsWith('/');
    }

    public static string Combine(string basePath, string relative)
    {
        if (string.IsNullOrWhiteSpace(relative))
            return basePath;

        if (IsAbsolute(relative))
            return PathUtils.NormalizeUnixPath(relative);

        string combined = basePath.TrimEnd('/') + "/" + relative;

        return PathUtils.NormalizeUnixPath(combined);
    }
}
