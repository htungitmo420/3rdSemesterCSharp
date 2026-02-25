using Application.DTO;

namespace Application.Interfaces;

public interface ITransactionHistoryService
{
    IEnumerable<TransactionHistoryDto> GetHistory(Guid sessionId);
}
