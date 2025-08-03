namespace PayHub.Domain.Entities;

public class Transaction
{
    public int Id { get; set; }
    public int WalletId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public virtual Wallet Wallet { get; set; } = null!;
}

public enum TransactionType
{
    Debit = 0,
    Credit = 1
}