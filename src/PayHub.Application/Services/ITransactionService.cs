using PayHub.Application.DTOs;

namespace PayHub.Application.Services;

public interface ITransactionService
{
    Task<TransactionDto?> GetByIdAsync(int id);
    Task<IEnumerable<TransactionDto>> GetByWalletIdAsync(int walletId);
    Task<IEnumerable<TransactionDto>> GetAllAsync();
    
    // Método optimizado con paginación
    Task<IEnumerable<TransactionDto>> GetByWalletIdPaginatedAsync(int walletId, int page = 1, int pageSize = 20);
}