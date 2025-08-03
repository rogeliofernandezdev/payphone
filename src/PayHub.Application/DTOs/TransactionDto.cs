using PayHub.Domain.Entities;

namespace PayHub.Application.DTOs;

public class TransactionDto
{
    public int Id { get; set; }
    public int WalletId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public string TypeDescription => Type == TransactionType.Credit ? "Crédito" : "Débito";
    public DateTime CreatedAt { get; set; }
    public WalletDto? Wallet { get; set; }
}