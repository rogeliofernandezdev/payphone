using Microsoft.EntityFrameworkCore;
using PayHub.Domain.Entities;
using PayHub.Domain.Repositories;
using PayHub.Infrastructure.Data;

namespace PayHub.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly PayHubDbContext _context;

    public UserRepository(PayHubDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    // Método optimizado para obtener usuario con billeteras (cuando se necesite)
    public async Task<User?> GetByIdWithWalletsAsync(int id)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(u => u.Wallets)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    // Método optimizado para autenticación (con billeteras si es necesario)
    public async Task<User?> GetByEmailWithWalletsAsync(string email)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(u => u.Wallets)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByDocumentIdAsync(string documentId)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.DocumentId == documentId);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .Take(100) // Limitar resultados por defecto
            .ToListAsync();
    }

    // Método optimizado con paginación
    public async Task<IEnumerable<User>> GetAllPaginatedAsync(int page = 1, int pageSize = 50)
    {
        return await _context.Users
            .AsNoTracking()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<User> CreateAsync(User user)
    {
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Users.AnyAsync(u => u.Id == id);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<bool> DocumentIdExistsAsync(string documentId)
    {
        return await _context.Users.AnyAsync(u => u.DocumentId == documentId);
    }
}