using Domain.Domains;
using Domain.Interfaces;

namespace Infrastructure.Repositories;

public class InMemoryAccountRepository : IAccountRepository
{
    private readonly Dictionary<string, Account> _accounts = new();

    public Account? GetByAccountNumber(string accountNumber)
    {
        _accounts.TryGetValue(accountNumber, out Account? acc);
        return acc;
    }

    public void SaveAccount(Account account)
    {
        _accounts[account.AccountNumber] = account;
    }
}
