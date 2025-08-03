using PayHub.Application.DTOs;
using PayHub.Domain.Entities;

namespace PayHub.Application.Services;

public interface IUserService
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByDocumentIdAsync(string documentId);
    Task<IEnumerable<User>> GetAllAsync();
    Task<User> CreateAsync(CreateUserDto createUserDto);
    Task<User> UpdateAsync(int id, UpdateUserDto updateUserDto);
    Task DeleteAsync(int id);
    Task<User?> AuthenticateAsync(string email, string password);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> DocumentIdExistsAsync(string documentId);
}