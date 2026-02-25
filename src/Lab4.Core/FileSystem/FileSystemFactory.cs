using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Local;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public static class FileSystemFactory
{
    private static readonly Dictionary<string, Func<IFileSystem>> Factories = new()
    {
        ["local"] = () => new LocalFileSystem(),
    };

    public static IFileSystem Create(string mode)
    {
        string normalizedMode = mode.ToLowerInvariant();

        if (Factories.TryGetValue(normalizedMode, out Func<IFileSystem>? factory))
            return factory();

        throw new NotSupportedException($"Filesystem mode '{mode}' is not supported.");
    }
}