using Application.DTO;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Domains;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accounts;
    private readonly ISessionService _sessions;
    private readonly ITransactionHistoryRepository _transactions;
    private readonly ISessionRepository _sessionRepository;

    public AccountService(
        IAccountRepository account,
        ISessionService session,
        ITransactionHistoryRepository transaction,
        ISessionRepository sessionRepository)
    {
        _accounts = account;
        _sessions = session;
        _transactions = transaction;
        _sessionRepository = sessionRepository;
    }

    public AccountDto CreateAccount(string accountNumber, string pinCode)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new InvalidOperationException("Account number is required.");

        if (string.IsNullOrWhiteSpace(pinCode))
            throw new InvalidOperationException("PIN Code is required.");

        Account? existing = _accounts.GetByAccountNumber(accountNumber);

        if (existing != null)
            throw new InvalidOperationException("Account already exists.");

        var acc = new Account
        {
            AccountNumber = accountNumber,
            PINCode = pinCode,
            Balance = 0,
        };

        _accounts.SaveAccount(acc);

        return MapToDto(acc);
    }

    public AccountDto GetAccount(string accountNumber)
    {
        Account account = _accounts.GetByAccountNumber(accountNumber)
            ?? throw new UnauthorizedException("Account not found");

        return MapToDto(account);
    }

    public decimal GetBalance(Guid sessionId)
    {
        _sessions.ValidateSession(sessionId);
        Session session = GetSessionEntity(sessionId);

        if (session.Type != SessionType.User)
            throw new UnauthorizedException("Only user session allowed.");

        if (session.AccountNumber is null)
            throw new UnauthorizedException("Session does not have an associated account.");

        Account acc = GetAccountEntity(session.AccountNumber);

        return acc.Balance;
    }

    public void Deposit(Guid sessionId, decimal amount)
    {
        _sessions.ValidateSession(sessionId);
        Session session = GetSessionEntity(sessionId);

        if (session.Type != SessionType.User)
            throw new UnauthorizedException("Only user session allowed.");

        if (session.AccountNumber is null)
            throw new UnauthorizedException("Session does not have an associated account.");

        Account acc = GetAccountEntity(session.AccountNumber);

        if (amount <= 0)
            throw new InvalidOperationException("Amount must be positive");

        acc.Balance += amount;

        _accounts.SaveAccount(acc);

        _transactions.AddTransaction(new TransactionHistory
        {
            OperationId = Guid.NewGuid(),
            TimeStamp = DateTime.UtcNow,
            AccountNumber = acc.AccountNumber,
            Amount = amount,
            Type = OperationType.Deposit,
        });
    }

    public void Withdraw(Guid sessionId, decimal amount)
    {
        _sessions.ValidateSession(sessionId);
        Session session = GetSessionEntity(sessionId);

        if (session.Type != SessionType.User)
            throw new UnauthorizedException("Only user session allowed.");

        if (session.AccountNumber is null)
            throw new UnauthorizedException("Session does not have an associated account.");

        Account acc = GetAccountEntity(session.AccountNumber);

        if (amount <= 0)
            throw new InvalidOperationException("Amount must be positive");

        if (acc.Balance < amount)
            throw new InsufficientFundsException("Not enough balance.");

        acc.Balance -= amount;
        _accounts.SaveAccount(acc);

        _transactions.AddTransaction(new TransactionHistory
        {
            OperationId = Guid.NewGuid(),
            TimeStamp = DateTime.UtcNow,
            AccountNumber = acc.AccountNumber,
            Amount = amount,
            Type = OperationType.Withdraw,
        });
    }

    private static AccountDto MapToDto(Account account)
    {
        return new AccountDto
        {
            AccountNumber = account.AccountNumber,
            Balance = account.Balance,
        };
    }

    private Account GetAccountEntity(string accountNumber)
    {
        return _accounts.GetByAccountNumber(accountNumber)
            ?? throw new UnauthorizedException("Account not found");
    }

    private Session GetSessionEntity(Guid sessionId)
    {
        return _sessionRepository.GetBySessionId(sessionId)
            ?? throw new UnauthorizedException("Session not found");
    }
}