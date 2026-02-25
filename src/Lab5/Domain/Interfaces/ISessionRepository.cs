using Domain.Domains;

namespace Domain.Interfaces;

public interface ISessionRepository
{
    Session? GetBySessionId(Guid sessionId);

    void SaveSession(Session session);
}
