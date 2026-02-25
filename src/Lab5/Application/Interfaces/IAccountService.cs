using Application.DTO;

namespace Application.Interfaces;

public interface IAccountService
{
    AccountDto CreateAccount(string accountNumber, string pinCode);

    AccountDto GetAccount(string accountNumber);

    decimal GetBalance(Guid sessionId);

    void Deposit(Guid sessionId, decimal amount);

    void Withdraw(Guid sessionId, decimal amount);
}
