using Application.Config;
using Application.DTO;
using Application.Exceptions;
using Application.Services;
using Domain.Domains;
using Domain.Enums;
using Domain.Interfaces;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class Lab5Tests
{
    [Fact]
    public void CreateAccount_WithAdminSession()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        AccountDto result = accountService.CreateAccount("111222", "9999");

        Assert.Equal("111222", result.AccountNumber);
        Assert.Equal(0m, result.Balance);

        accountRepo.Received(1).SaveAccount(Arg.Is<Account>(a =>
            a.AccountNumber == "111222" &&
            a.PINCode == "9999" &&
            a.Balance == 0m));
    }

    [Fact]
    public void CreateAccount_WithDuplicateAccountNumber()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var existingAccount = new Account
        {
            AccountNumber = "123456",
            PINCode = "1234",
            Balance = 500m,
        };

        accountRepo.GetByAccountNumber("123456").Returns(existingAccount);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            accountService.CreateAccount("123456", "5678"));

        Assert.Equal("Account already exists.", exception.Message);

        accountRepo.DidNotReceive().SaveAccount(Arg.Any<Account>());
    }

    [Fact]
    public void CreateAccount_WithEmptyAccountNumber()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            accountService.CreateAccount(string.Empty, "1234"));

        Assert.Equal("Account number is required.", exception.Message);
    }

    [Fact]
    public void CreateAccount_WithEmptyPinCode()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            accountService.CreateAccount("123456", string.Empty));

        Assert.Equal("PIN Code is required.", exception.Message);
    }

    [Fact]
    public void GetBalance_WithAdminSession()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var adminSession = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.Admin,
            AccountNumber = null,
        };

        sessionRepo.GetBySessionId(adminSession.SessionId).Returns(adminSession);

        Assert.Throws<UnauthorizedException>(() =>
            accountService.GetBalance(adminSession.SessionId));
    }

    [Fact]
    public void GetBalance_WithInvalidSession()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var invalidSessionId = Guid.NewGuid();

        sessionRepo.GetBySessionId(invalidSessionId).Returns((Session?)null);

        Assert.Throws<UnauthorizedException>(() =>
            accountService.GetBalance(invalidSessionId));
    }

    [Fact]
    public void CreateAdminSession_WithCorrectPassword()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);

        SessionDto result = sessionService.CreateAdminSession("1234");

        Assert.NotEqual(Guid.Empty, result.SessionId);
        Assert.Equal("Admin", result.Type);

        sessionRepo.Received(1).SaveSession(Arg.Is<Session>(s =>
            s.Type == SessionType.Admin &&
            s.AccountNumber == null));
    }

    [Fact]
    public void CreateAdminSession_WithIncorrectPassword()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);

        UnauthorizedException exception = Assert.Throws<UnauthorizedException>(() =>
            sessionService.CreateAdminSession("4321"));

        Assert.Equal("Invalid system password.", exception.Message);

        sessionRepo.DidNotReceive().SaveSession(Arg.Any<Session>());
    }

    [Fact]
    public void Withdraw_WithSufficientBalance()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var testAccount = new Account
        {
            AccountNumber = "123456",
            PINCode = "1234",
            Balance = 1000m,
        };

        var testSession = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.User,
            AccountNumber = "123456",
        };

        accountRepo.GetByAccountNumber("123456").Returns(testAccount);
        sessionRepo.GetBySessionId(testSession.SessionId).Returns(testSession);

        accountService.Withdraw(testSession.SessionId, 300m);

        accountRepo.Received(1).SaveAccount(Arg.Is<Account>(a =>
            a.AccountNumber == "123456" &&
            a.Balance == 700m));

        transactionRepo.Received(1).AddTransaction(Arg.Is<TransactionHistory>(t =>
            t.AccountNumber == "123456" &&
            t.Amount == 300m &&
            t.Type == OperationType.Withdraw));
    }

    [Fact]
    public void Withdraw_WithInsufficientBalance()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var testAccount = new Account
        {
            AccountNumber = "123456",
            PINCode = "1234",
            Balance = 100m,
        };

        var testSession = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.User,
            AccountNumber = "123456",
        };

        accountRepo.GetByAccountNumber("123456").Returns(testAccount);
        sessionRepo.GetBySessionId(testSession.SessionId).Returns(testSession);

        Assert.Throws<InsufficientFundsException>(() =>
            accountService.Withdraw(testSession.SessionId, 500m));

        accountRepo.DidNotReceive().SaveAccount(Arg.Any<Account>());

        transactionRepo.DidNotReceive().AddTransaction(Arg.Any<TransactionHistory>());
    }

    [Fact]
    public void Deposit_UpdateBalance()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var testAccount = new Account
        {
            AccountNumber = "123456",
            PINCode = "1234",
            Balance = 500m,
        };

        var testSession = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.User,
            AccountNumber = "123456",
        };

        accountRepo.GetByAccountNumber("123456").Returns(testAccount);
        sessionRepo.GetBySessionId(testSession.SessionId).Returns(testSession);

        accountService.Deposit(testSession.SessionId, 250m);

        accountRepo.Received(1).SaveAccount(Arg.Is<Account>(a =>
            a.AccountNumber == "123456" &&
            a.Balance == 750m));

        transactionRepo.Received(1).AddTransaction(Arg.Is<TransactionHistory>(t =>
            t.AccountNumber == "123456" &&
            t.Amount == 250m &&
            t.Type == OperationType.Deposit));
    }

    [Fact]
    public void Withdraw_WithAdminSession()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var adminSession = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.Admin,
            AccountNumber = null,
        };

        sessionRepo.GetBySessionId(adminSession.SessionId).Returns(adminSession);

        Assert.Throws<UnauthorizedException>(() =>
            accountService.Withdraw(adminSession.SessionId, 100m));
    }

    [Fact]
    public void Deposit_WithAdminSession()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var adminSession = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.Admin,
            AccountNumber = null,
        };

        sessionRepo.GetBySessionId(adminSession.SessionId).Returns(adminSession);

        Assert.Throws<UnauthorizedException>(() =>
            accountService.Deposit(adminSession.SessionId, 100m));
    }

    [Fact]
    public void CreateAccount_SaveAccountWithCorrectData()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        AccountDto result = accountService.CreateAccount("987654", "5678");

        Assert.Equal("987654", result.AccountNumber);
        Assert.Equal(0m, result.Balance);

        accountRepo.Received(1).SaveAccount(Arg.Is<Account>(a =>
            a.AccountNumber == "987654" &&
            a.PINCode == "5678" &&
            a.Balance == 0m));
    }

    [Fact]
    public void GetBalance_ReturnCorrectBalance()
    {
        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepo = Substitute.For<ISessionRepository>();
        ITransactionHistoryRepository transactionRepo = Substitute.For<ITransactionHistoryRepository>();
        var config = new SystemConfig { SystemPassword = "1234" };

        var sessionService = new SessionService(sessionRepo, accountRepo, config);
        var accountService = new AccountService(accountRepo, sessionService, transactionRepo, sessionRepo);

        var testAccount = new Account
        {
            AccountNumber = "123456",
            PINCode = "1234",
            Balance = 1500m,
        };

        var testSession = new Session
        {
            SessionId = Guid.NewGuid(),
            Type = SessionType.User,
            AccountNumber = "123456",
        };

        accountRepo.GetByAccountNumber("123456").Returns(testAccount);
        sessionRepo.GetBySessionId(testSession.SessionId).Returns(testSession);

        decimal balance = accountService.GetBalance(testSession.SessionId);

        Assert.Equal(1500m, balance);
    }
}