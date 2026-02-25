using Domain.Domains;
using Domain.Interfaces;

namespace Infrastructure.Repositories;

public class InMemoryTransactionHistoryRepository : ITransactionHistoryRepository
{
    private readonly List<TransactionHistory> _transactions = new();

    public void AddTransaction(TransactionHistory transaction)
    {
        _transactions.Add(transaction);
    }

    public IEnumerable<TransactionHistory> GetByAccountNumber(string accountNumber)
    {
        return _transactions.Where(t => t.AccountNumber == accountNumber);
    }
}
