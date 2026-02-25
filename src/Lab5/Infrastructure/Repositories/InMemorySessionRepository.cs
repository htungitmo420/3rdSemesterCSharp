using Domain.Domains;
using Domain.Interfaces;

namespace Infrastructure.Repositories;

public class InMemorySessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, Session> _session = new();

    public Session? GetBySessionId(Guid sessionId)
    {
        _session.TryGetValue(sessionId, out Session? session);
        return session;
    }

    public void SaveSession(Session session)
    {
        _session[session.SessionId] = session;
    }
}
