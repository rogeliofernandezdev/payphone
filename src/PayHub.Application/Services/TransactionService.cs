using PayHub.Application.DTOs;
using PayHub.Domain.Entities;
using PayHub.Domain.Repositories;

namespace PayHub.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IWalletRepository _walletRepository;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IWalletRepository walletRepository)
    {
        _transactionRepository = transactionRepository;
        _walletRepository = walletRepository;
    }

    public async Task<TransactionDto?> GetByIdAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null) return null;

        var wallet = await _walletRepository.GetByIdAsync(transaction.WalletId);
        return MapToDto(transaction, wallet);
    }

    public async Task<IEnumerable<TransactionDto>> GetByWalletIdAsync(int walletId)
    {
        // Usar método optimizado para obtener transacciones recientes por defecto
        var transactions = await _transactionRepository.GetRecentTransactionsAsync(walletId, 50);
        var wallet = await _walletRepository.GetByIdWithUserAsync(walletId);
        
        return transactions.Select(t => MapToDto(t, wallet));
    }

    // Nuevo método para paginación
    public async Task<IEnumerable<TransactionDto>> GetByWalletIdPaginatedAsync(int walletId, int page = 1, int pageSize = 20)
    {
        var transactions = await _transactionRepository.GetByWalletIdPaginatedAsync(walletId, page, pageSize);
        var wallet = await _walletRepository.GetByIdWithUserAsync(walletId);
        
        return transactions.Select(t => MapToDto(t, wallet));
    }

    public async Task<IEnumerable<TransactionDto>> GetAllAsync()
    {
        var transactions = await _transactionRepository.GetAllAsync();
        var result = new List<TransactionDto>();

        foreach (var transaction in transactions)
        {
            var wallet = await _walletRepository.GetByIdAsync(transaction.WalletId);
            result.Add(MapToDto(transaction, wallet));
        }

        return result;
    }

    private static TransactionDto MapToDto(Transaction transaction, Wallet? wallet)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            WalletId = transaction.WalletId,
            Amount = transaction.Amount,
            Type = transaction.Type,
            CreatedAt = transaction.CreatedAt,
            Wallet = wallet == null ? null : new WalletDto
            {
                Id = wallet.Id,
                UserId = wallet.UserId,
                Balance = wallet.Balance,
                CreatedAt = wallet.CreatedAt,
                UpdatedAt = wallet.UpdatedAt,
                User = wallet.User != null ? new UserDto
                {
                    Id = wallet.User.Id,
                    Email = wallet.User.Email,
                    DocumentId = wallet.User.DocumentId,
                    Name = wallet.User.Name,
                    CreatedAt = wallet.User.CreatedAt,
                    UpdatedAt = wallet.User.UpdatedAt
                } : null
            }
        };
    }
}