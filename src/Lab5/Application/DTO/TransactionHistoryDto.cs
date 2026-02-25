namespace Application.DTO;

public class TransactionHistoryDto
{
    public string Type { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; }
}