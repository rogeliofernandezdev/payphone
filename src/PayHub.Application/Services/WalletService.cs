using FluentValidation;
using PayHub.Application.DTOs;
using PayHub.Application.Validators;
using PayHub.Domain.Entities;
using PayHub.Domain.Repositories;

namespace PayHub.Application.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUserRepository _userRepository;
    private readonly CreateWalletValidator _createWalletValidator;
    private readonly TransferValidator _transferValidator;

    public WalletService(
        IWalletRepository walletRepository,
        ITransactionRepository transactionRepository,
        IUserRepository userRepository,
        CreateWalletValidator createWalletValidator,
        TransferValidator transferValidator)
    {
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _userRepository = userRepository;
        _createWalletValidator = createWalletValidator;
        _transferValidator = transferValidator;
    }

    public async Task<WalletDto?> GetByIdAsync(int id)
    {
        var wallet = await _walletRepository.GetByIdAsync(id);
        return wallet == null ? null : MapToDto(wallet);
    }

    public async Task<IEnumerable<WalletDto>> GetByUserIdAsync(int userId)
    {
        var wallets = await _walletRepository.GetByUserIdAsync(userId);
        return wallets.Select(MapToDto);
    }

    public async Task<IEnumerable<WalletDto>> GetAllAsync()
    {
        var wallets = await _walletRepository.GetAllAsync();
        return wallets.Select(MapToDto);
    }

    public async Task<WalletDto> CreateAsync(CreateWalletDto createWalletDto)
    {
        var validationResult = await _createWalletValidator.ValidateAsync(createWalletDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Verificar que el usuario existe
        var user = await _userRepository.GetByIdAsync(createWalletDto.UserId);
        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        var wallet = new Wallet
        {
            UserId = createWalletDto.UserId,
            Balance = createWalletDto.InitialBalance,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var createdWallet = await _walletRepository.CreateAsync(wallet);

        // Si hay saldo inicial, crear transacción de crédito
        if (createWalletDto.InitialBalance > 0)
        {
            var initialTransaction = new Transaction
            {
                WalletId = createdWallet.Id,
                Amount = createWalletDto.InitialBalance,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow
            };
            await _transactionRepository.CreateAsync(initialTransaction);
        }

        return MapToDto(createdWallet);
    }

    public async Task<WalletDto> UpdateAsync(int id, UpdateWalletDto updateWalletDto)
    {
        var wallet = await _walletRepository.GetByIdAsync(id);
        if (wallet == null)
        {
            throw new InvalidOperationException("Billetera no encontrada");
        }

        if (updateWalletDto.Balance.HasValue)
        {
            if (updateWalletDto.Balance.Value < 0)
            {
                throw new ArgumentException("El balance no puede ser negativo");
            }
            wallet.Balance = updateWalletDto.Balance.Value;
        }

        wallet.UpdatedAt = DateTime.UtcNow;

        var updatedWallet = await _walletRepository.UpdateAsync(wallet);
        return MapToDto(updatedWallet);
    }

    public async Task DeleteAsync(int id)
    {
        var exists = await _walletRepository.ExistsAsync(id);
        if (!exists)
        {
            throw new InvalidOperationException("Billetera no encontrada");
        }

        await _walletRepository.DeleteAsync(id);
    }

    public async Task<bool> TransferAsync(TransferDto transferDto)
    {
        var validationResult = await _transferValidator.ValidateAsync(transferDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var fromWallet = await _walletRepository.GetByIdAsync(transferDto.FromWalletId);
        if (fromWallet == null)
        {
            throw new InvalidOperationException("Billetera origen no encontrada");
        }

        var toWallet = await _walletRepository.GetByIdAsync(transferDto.ToWalletId);
        if (toWallet == null)
        {
            throw new InvalidOperationException("Billetera destino no encontrada");
        }

        if (fromWallet.Balance < transferDto.Amount)
        {
            throw new InvalidOperationException("Saldo insuficiente para realizar la transferencia");
        }

        // Realizar la transferencia
        fromWallet.Balance -= transferDto.Amount;
        fromWallet.UpdatedAt = DateTime.UtcNow;
        
        toWallet.Balance += transferDto.Amount;
        toWallet.UpdatedAt = DateTime.UtcNow;

        await _walletRepository.UpdateAsync(fromWallet);
        await _walletRepository.UpdateAsync(toWallet);

        // Crear transacciones
        var debitTransaction = new Transaction
        {
            WalletId = fromWallet.Id,
            Amount = transferDto.Amount,
            Type = TransactionType.Debit,
            CreatedAt = DateTime.UtcNow
        };

        var creditTransaction = new Transaction
        {
            WalletId = toWallet.Id,
            Amount = transferDto.Amount,
            Type = TransactionType.Credit,
            CreatedAt = DateTime.UtcNow
        };

        await _transactionRepository.CreateAsync(debitTransaction);
        await _transactionRepository.CreateAsync(creditTransaction);

        return true;
    }

    private static WalletDto MapToDto(Wallet wallet)
    {
        return new WalletDto
        {
            Id = wallet.Id,
            UserId = wallet.UserId,
            Balance = wallet.Balance,
            CreatedAt = wallet.CreatedAt,
            UpdatedAt = wallet.UpdatedAt,
            User = wallet.User != null ? new UserDto
            {
                Id = wallet.User.Id,
                Email = wallet.User.Email,
                DocumentId = wallet.User.DocumentId,
                Name = wallet.User.Name,
                CreatedAt = wallet.User.CreatedAt,
                UpdatedAt = wallet.User.UpdatedAt
            } : null
        };
    }
}