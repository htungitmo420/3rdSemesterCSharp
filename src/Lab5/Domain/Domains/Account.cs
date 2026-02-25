namespace Domain.Domains;

public class Account
{
    public string AccountNumber { get; set; } = string.Empty;

    public string PINCode { get; set; } = string.Empty;

    public decimal Balance { get; set; }
}
