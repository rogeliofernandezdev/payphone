using Microsoft.EntityFrameworkCore;
using PayHub.Domain.Entities;
using PayHub.Domain.Repositories;
using PayHub.Infrastructure.Data;

namespace PayHub.Infrastructure.Repositories;

public class WalletRepository : IWalletRepository
{
    private readonly PayHubDbContext _context;

    public WalletRepository(PayHubDbContext context)
    {
        _context = context;
    }

    public async Task<Wallet?> GetByIdAsync(int id)
    {
        return await _context.Wallets
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    // Método optimizado para obtener wallet con usuario (cuando se necesite)
    public async Task<Wallet?> GetByIdWithUserAsync(int id)
    {
        return await _context.Wallets
            .AsNoTracking()
            .Include(w => w.User)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    // Método optimizado para obtener wallet con transacciones recientes
    public async Task<Wallet?> GetByIdWithRecentTransactionsAsync(int id, int transactionCount = 10)
    {
        var wallet = await _context.Wallets
            .AsNoTracking()
            .Include(w => w.User)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wallet != null)
        {
            var recentTransactions = await _context.Transactions
                .AsNoTracking()
                .Where(t => t.WalletId == id)
                .OrderByDescending(t => t.CreatedAt)
                .Take(transactionCount)
                .ToListAsync();
            
            wallet.Transactions = recentTransactions;
        }

        return wallet;
    }

    public async Task<IEnumerable<Wallet>> GetByUserIdAsync(int userId)
    {
        return await _context.Wallets
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Wallet>> GetAllAsync()
    {
        return await _context.Wallets
            .AsNoTracking()
            .Take(100) // Limitar resultados por defecto
            .ToListAsync();
    }

    // Método optimizado con paginación
    public async Task<IEnumerable<Wallet>> GetAllPaginatedAsync(int page = 1, int pageSize = 50)
    {
        return await _context.Wallets
            .AsNoTracking()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Wallet> CreateAsync(Wallet wallet)
    {
        _context.Wallets.Add(wallet);
        await _context.SaveChangesAsync();
        return wallet;
    }

    public async Task<Wallet> UpdateAsync(Wallet wallet)
    {
        _context.Wallets.Update(wallet);
        await _context.SaveChangesAsync();
        return wallet;
    }

    public async Task DeleteAsync(int id)
    {
        var wallet = await _context.Wallets.FindAsync(id);
        if (wallet != null)
        {
            _context.Wallets.Remove(wallet);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Wallets.AnyAsync(w => w.Id == id);
    }
}