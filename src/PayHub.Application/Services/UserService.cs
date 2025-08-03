using PayHub.Application.DTOs;
using PayHub.Domain.Entities;
using PayHub.Domain.Repositories;
using Microsoft.Extensions.Logging;


namespace PayHub.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _userRepository.GetByEmailAsync(email);
    }

    public async Task<User?> GetByDocumentIdAsync(string documentId)
    {
        return await _userRepository.GetByDocumentIdAsync(documentId);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<User> CreateAsync(CreateUserDto createUserDto)
    {
        // Validar que el email no exista
        if (await _userRepository.EmailExistsAsync(createUserDto.Email))
        {
            throw new InvalidOperationException("El email ya está registrado");
        }

        // Validar que el documento no exista
        if (await _userRepository.DocumentIdExistsAsync(createUserDto.DocumentId))
        {
            throw new InvalidOperationException("El documento de identidad ya está registrado");
        }

        var user = new User
        {
            Email = createUserDto.Email,
            PasswordHash = HashPassword(createUserDto.Password),
            DocumentId = createUserDto.DocumentId,
            Name = createUserDto.Name
        };

        var createdUser = await _userRepository.CreateAsync(user);
        _logger.LogInformation("Usuario creado con ID: {UserId}", createdUser.Id);
        
        return createdUser;
    }

    public async Task<User> UpdateAsync(int id, UpdateUserDto updateUserDto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        if (!string.IsNullOrEmpty(updateUserDto.Email) && updateUserDto.Email != user.Email)
        {
            if (await _userRepository.EmailExistsAsync(updateUserDto.Email))
            {
                throw new InvalidOperationException("El email ya está registrado");
            }
            user.Email = updateUserDto.Email;
        }

        if (!string.IsNullOrEmpty(updateUserDto.Password))
        {
            user.PasswordHash = HashPassword(updateUserDto.Password);
        }

        if (!string.IsNullOrEmpty(updateUserDto.Name))
        {
            user.Name = updateUserDto.Name;
        }

        var updatedUser = await _userRepository.UpdateAsync(user);
        _logger.LogInformation("Usuario actualizado con ID: {UserId}", updatedUser.Id);
        
        return updatedUser;
    }

    public async Task DeleteAsync(int id)
    {
        if (!await _userRepository.ExistsAsync(id))
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        await _userRepository.DeleteAsync(id);
        _logger.LogInformation("Usuario eliminado con ID: {UserId}", id);
    }

    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
        {
            return null;
        }

        if (!VerifyPassword(password, user.PasswordHash))
        {
            return null;
        }

        return user;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _userRepository.EmailExistsAsync(email);
    }

    public async Task<bool> DocumentIdExistsAsync(string documentId)
    {
        return await _userRepository.DocumentIdExistsAsync(documentId);
    }

    private static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}