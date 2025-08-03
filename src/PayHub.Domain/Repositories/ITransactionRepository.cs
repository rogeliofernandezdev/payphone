using PayHub.Domain.Entities;

namespace PayHub.Domain.Repositories;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(int id);
    Task<IEnumerable<Transaction>> GetByWalletIdAsync(int walletId);
    Task<IEnumerable<Transaction>> GetAllAsync();
    Task<Transaction> CreateAsync(Transaction transaction);
    
    // Métodos optimizados
    Task<IEnumerable<Transaction>> GetByWalletIdPaginatedAsync(int walletId, int page = 1, int pageSize = 50);
    Task<IEnumerable<Transaction>> GetRecentTransactionsAsync(int walletId, int count = 10);
}