using PayHub.Application.DTOs;

namespace PayHub.Application.Services;

public interface IWalletService
{
    Task<WalletDto?> GetByIdAsync(int id);
    Task<IEnumerable<WalletDto>> GetByUserIdAsync(int userId);
    Task<IEnumerable<WalletDto>> GetAllAsync();
    Task<WalletDto> CreateAsync(CreateWalletDto createWalletDto);
    Task<WalletDto> UpdateAsync(int id, UpdateWalletDto updateWalletDto);
    Task DeleteAsync(int id);
    Task<bool> TransferAsync(TransferDto transferDto);
}