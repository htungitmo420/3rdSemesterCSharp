using Application.DTO;

namespace Application.Interfaces;

public interface ISessionService
{
    SessionDto CreateUserSession(string accountNumber, string pinCode);

    SessionDto CreateAdminSession(string systemPassword);

    void ValidateSession(Guid sessionId);
}
