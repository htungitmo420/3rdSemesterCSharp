using Domain.Enums;

namespace Domain.Domains;

public class TransactionHistory
{
    public Guid OperationId { get; set; }

    public DateTime TimeStamp { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public OperationType Type { get; set; }
}
