using Microsoft.EntityFrameworkCore;
using PayHub.Domain.Entities;
using PayHub.Domain.Repositories;
using PayHub.Infrastructure.Data;

namespace PayHub.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly PayHubDbContext _context;

    public TransactionRepository(PayHubDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction?> GetByIdAsync(int id)
    {
        return await _context.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Transaction>> GetByWalletIdAsync(int walletId)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.WalletId == walletId)
            .OrderByDescending(t => t.CreatedAt)
            .Take(100) // Limitar a las últimas 100 transacciones por defecto
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        return await _context.Transactions
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Take(1000) // Limitar a las últimas 1000 transacciones por defecto
            .ToListAsync();
    }

    // Método optimizado con paginación
    public async Task<IEnumerable<Transaction>> GetByWalletIdPaginatedAsync(int walletId, int page = 1, int pageSize = 50)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.WalletId == walletId)
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    // Método optimizado para obtener transacciones recientes
    public async Task<IEnumerable<Transaction>> GetRecentTransactionsAsync(int walletId, int count = 10)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.WalletId == walletId)
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }
}