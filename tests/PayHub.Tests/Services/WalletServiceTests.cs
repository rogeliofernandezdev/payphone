using FluentAssertions;
using FluentValidation;
using Moq;
using PayHub.Application.DTOs;
using PayHub.Application.Services;
using PayHub.Application.Validators;
using PayHub.Domain.Entities;
using PayHub.Domain.Repositories;
using Xunit;

namespace PayHub.Tests.Services;

public class WalletServiceTests
{
    private readonly Mock<IWalletRepository> _walletRepositoryMock;
    private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly CreateWalletValidator _createWalletValidator;
    private readonly TransferValidator _transferValidator;
    private readonly WalletService _walletService;

    public WalletServiceTests()
    {
        _walletRepositoryMock = new Mock<IWalletRepository>();
        _transactionRepositoryMock = new Mock<ITransactionRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _createWalletValidator = new CreateWalletValidator();
        _transferValidator = new TransferValidator();
        _walletService = new WalletService(
            _walletRepositoryMock.Object,
            _transactionRepositoryMock.Object,
            _userRepositoryMock.Object,
            _createWalletValidator,
            _transferValidator);
    }

    [Fact]
    public async Task CreateAsync_ValidWallet_ShouldCreateWallet()
    {
        // Arrange
        var createWalletDto = new CreateWalletDto
        {
            UserId = 1,
            InitialBalance = 1000
        };

        var user = new User
        {
            Id = 1,
            Email = "test@email.com",
            DocumentId = "12345678",
            Name = "Juan Pérez"
        };

        var expectedWallet = new Wallet
        {
            Id = 1,
            UserId = createWalletDto.UserId,
            Balance = createWalletDto.InitialBalance,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            User = user
        };

        _userRepositoryMock.Setup(x => x.GetByIdAsync(createWalletDto.UserId))
            .ReturnsAsync(user);
        _walletRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Wallet>()))
            .ReturnsAsync(expectedWallet);
        _transactionRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Transaction>()))
            .ReturnsAsync(new Transaction());

        // Act
        var result = await _walletService.CreateAsync(createWalletDto);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(createWalletDto.UserId);
        result.Balance.Should().Be(createWalletDto.InitialBalance);
        _walletRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Wallet>()), Times.Once);
        _transactionRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Transaction>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_UserNotFound_ShouldThrowException()
    {
        // Arrange
        var createWalletDto = new CreateWalletDto
        {
            UserId = 999,
            InitialBalance = 1000
        };

        _userRepositoryMock.Setup(x => x.GetByIdAsync(createWalletDto.UserId))
            .ReturnsAsync((User?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _walletService.CreateAsync(createWalletDto));
        exception.Message.Should().Contain("Usuario no encontrado");
    }

    [Fact]
    public async Task TransferAsync_ValidTransfer_ShouldCompleteTransfer()
    {
        // Arrange
        var transferDto = new TransferDto
        {
            FromWalletId = 1,
            ToWalletId = 2,
            Amount = 500
        };

        var fromWallet = new Wallet
        {
            Id = 1,
            Balance = 1000,
            UpdatedAt = DateTime.UtcNow
        };

        var toWallet = new Wallet
        {
            Id = 2,
            Balance = 500,
            UpdatedAt = DateTime.UtcNow
        };

        _walletRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(fromWallet);
        _walletRepositoryMock.Setup(x => x.GetByIdAsync(2)).ReturnsAsync(toWallet);
        _walletRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Wallet>()))
            .ReturnsAsync((Wallet w) => w);
        _transactionRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Transaction>()))
            .ReturnsAsync(new Transaction());

        // Act
        var result = await _walletService.TransferAsync(transferDto);

        // Assert
        result.Should().BeTrue();
        fromWallet.Balance.Should().Be(500);
        toWallet.Balance.Should().Be(1000);
        _walletRepositoryMock.Verify(x => x.UpdateAsync(fromWallet), Times.Once);
        _walletRepositoryMock.Verify(x => x.UpdateAsync(toWallet), Times.Once);
        _transactionRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Transaction>()), Times.Exactly(2));
    }

    [Fact]
    public async Task TransferAsync_InsufficientBalance_ShouldThrowException()
    {
        // Arrange
        var transferDto = new TransferDto
        {
            FromWalletId = 1,
            ToWalletId = 2,
            Amount = 1500
        };

        var fromWallet = new Wallet
        {
            Id = 1,
            Balance = 1000
        };

        var toWallet = new Wallet
        {
            Id = 2,
            Balance = 500
        };

        _walletRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(fromWallet);
        _walletRepositoryMock.Setup(x => x.GetByIdAsync(2)).ReturnsAsync(toWallet);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _walletService.TransferAsync(transferDto));
        exception.Message.Should().Contain("Saldo insuficiente");
    }

    [Theory]
    [InlineData(0, -100)] // UserId inválido y balance negativo
    [InlineData(-1, 1000)] // UserId negativo
    public async Task CreateAsync_InvalidData_ShouldThrowValidationException(
        int userId, decimal initialBalance)
    {
        // Arrange
        var createWalletDto = new CreateWalletDto
        {
            UserId = userId,
            InitialBalance = initialBalance
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _walletService.CreateAsync(createWalletDto));
    }
}