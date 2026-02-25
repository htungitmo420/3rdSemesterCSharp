using Application.DTO;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Domains;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class TransactionHistoryService : ITransactionHistoryService
{
    private readonly ISessionService _sessions;
    private readonly ITransactionHistoryRepository _transactions;
    private readonly ISessionRepository _sessionRepository;

    public TransactionHistoryService(
        ISessionService session,
        ITransactionHistoryRepository transaction,
        ISessionRepository sessionRepository)
    {
        _sessions = session;
        _transactions = transaction;
        _sessionRepository = sessionRepository;
    }

    public IEnumerable<TransactionHistoryDto> GetHistory(Guid sessionId)
    {
        _sessions.ValidateSession(sessionId);
        Session session = _sessionRepository.GetBySessionId(sessionId)
            ?? throw new UnauthorizedException("Session not found.");

        if (session.Type != SessionType.User)
            throw new UnauthorizedException("Only user session allowed.");

        if (session.AccountNumber is null)
        {
            throw new UnauthorizedException("Session does not have an associated account.");
        }

        IEnumerable<TransactionHistory> transactions = _transactions.GetByAccountNumber(session.AccountNumber);

        return transactions.Select(MapToDto);
    }

    private static TransactionHistoryDto MapToDto(TransactionHistory transaction)
    {
        return new TransactionHistoryDto
        {
            Type = transaction.Type.ToString(),
            Amount = transaction.Amount,
            CreatedAt = transaction.TimeStamp,
        };
    }
}