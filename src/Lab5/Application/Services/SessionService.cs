using Application.Config;
using Application.DTO;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Domains;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessions;
    private readonly IAccountRepository _accounts;
    private readonly SystemConfig _config;

    public SessionService(ISessionRepository sessions, IAccountRepository accounts, SystemConfig config)
    {
        _sessions = sessions;
        _accounts = accounts;
        _config = config;
    }

    public SessionDto CreateAdminSession(string systemPassword)
    {
        if (systemPassword != _config.SystemPassword)
            throw new UnauthorizedException("Invalid system password.");

        var session = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.Admin,
            AccountNumber = null,
        };

        _sessions.SaveSession(session);

        return MapToDto(session);
    }

    public SessionDto CreateUserSession(string accountNumber, string pinCode)
    {
        Account? acc = _accounts.GetByAccountNumber(accountNumber)
            ?? throw new UnauthorizedException("Account not found.");

        if (acc.PINCode != pinCode)
            throw new UnauthorizedException("Invalid PIN.");

        var session = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.User,
            AccountNumber = accountNumber,
        };

        _sessions.SaveSession(session);

        return MapToDto(session);
    }

    public void ValidateSession(Guid sessionId)
    {
        _ = _sessions.GetBySessionId(sessionId)
            ?? throw new UnauthorizedException("Session not found.");
    }

    private static SessionDto MapToDto(Session session)
    {
        return new SessionDto
        {
            SessionId = session.SessionId,
            Type = session.Type.ToString(),
        };
    }
}