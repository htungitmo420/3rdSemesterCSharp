using Domain.Enums;

namespace Domain.Domains;

public class Session
{
    public Guid SessionId { get; set; }

    public SessionType Type { get; set; }

    public string? AccountNumber { get; set; }
}
