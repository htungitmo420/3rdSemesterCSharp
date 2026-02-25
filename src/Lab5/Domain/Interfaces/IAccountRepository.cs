using Domain.Domains;

namespace Domain.Interfaces;

public interface IAccountRepository
{
    Account? GetByAccountNumber(string accountNumber);

    void SaveAccount(Account account);
}
