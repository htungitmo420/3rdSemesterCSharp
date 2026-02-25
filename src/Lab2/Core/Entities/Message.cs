namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;

public class Message
{
    public string Header { get; }

    public string Body { get; }

    public ImportanceLevel ImportanceLvl { get; }

    public Message(string header, string body, ImportanceLevel importanceLvl)
    {
        Header = header;
        Body = body;
        ImportanceLvl = importanceLvl;
    }
}
