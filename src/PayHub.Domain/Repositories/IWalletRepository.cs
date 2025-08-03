using PayHub.Domain.Entities;

namespace PayHub.Domain.Repositories;

public interface IWalletRepository
{
    Task<Wallet?> GetByIdAsync(int id);
    Task<IEnumerable<Wallet>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Wallet>> GetAllAsync();
    Task<Wallet> CreateAsync(Wallet wallet);
    Task<Wallet> UpdateAsync(Wallet wallet);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    
    // Métodos optimizados
    Task<Wallet?> GetByIdWithUserAsync(int id);
    Task<Wallet?> GetByIdWithRecentTransactionsAsync(int id, int transactionCount = 10);
    Task<IEnumerable<Wallet>> GetAllPaginatedAsync(int page = 1, int pageSize = 50);
}