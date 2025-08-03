namespace PayHub.Domain.Entities;

public class Wallet
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Relación con User
    public virtual User User { get; set; } = null!;
    
    // Relación con Transactions
    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}