using Domain.Domains;

namespace Domain.Interfaces;

public interface ITransactionHistoryRepository
{
    void AddTransaction(TransactionHistory transaction);

    IEnumerable<TransactionHistory> GetByAccountNumber(string accountNumber);
}
