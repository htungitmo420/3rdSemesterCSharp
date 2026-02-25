using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class ParseContext
{
    public string? CommandName { get; set; }

    public string? SubCommand { get; set; }

    public Collection<string> PositionArgs { get; } = new();

    public Dictionary<string, string> Flags { get; } = new();

    public string? GetFlag(string flagName)
    {
        return Flags.TryGetValue(flagName, out string? value) ? value : null;
    }

    public bool HasFlag(string flagName)
    {
        return Flags.ContainsKey(flagName);
    }
}
