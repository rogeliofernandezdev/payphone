using PayHub.Domain.Entities;

namespace PayHub.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByDocumentIdAsync(string documentId);
    Task<IEnumerable<User>> GetAllAsync();
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> DocumentIdExistsAsync(string documentId);
    
    // Métodos optimizados
    Task<User?> GetByIdWithWalletsAsync(int id);
    Task<User?> GetByEmailWithWalletsAsync(string email);
    Task<IEnumerable<User>> GetAllPaginatedAsync(int page = 1, int pageSize = 50);
}