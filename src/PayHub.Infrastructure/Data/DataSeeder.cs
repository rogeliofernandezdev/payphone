using Microsoft.EntityFrameworkCore;
using PayHub.Domain.Entities;

using BCrypt.Net;

namespace PayHub.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(PayHubDbContext context)
    {
        // Verificar si ya hay datos
        if (await context.Users.AnyAsync())
        {
            return; // Ya hay datos, no hacer nada
        }

        // Crear usuarios de prueba
        var users = new List<User>
        {
            new User
            {
                Email = "juan.perez@email.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                DocumentId = "12345678",
                Name = "Juan Pérez",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new User
            {
                Email = "maria.garcia@email.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                DocumentId = "87654321",
                Name = "María García",
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-25)
            },
            new User
            {
                Email = "carlos.lopez@email.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                DocumentId = "11223344",
                Name = "Carlos López",
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-20)
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        // Crear billeteras para cada usuario
        var wallets = new List<Wallet>
        {
            new Wallet
            {
                UserId = users[0].Id,
                Balance = 1500.00m,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new Wallet
            {
                UserId = users[1].Id,
                Balance = 2300.50m,
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Wallet
            {
                UserId = users[2].Id,
                Balance = 850.75m,
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-3)
            }
        };

        await context.Wallets.AddRangeAsync(wallets);
        await context.SaveChangesAsync();

        // Crear transacciones históricas
        var transactions = new List<Transaction>
        {
            // Transacciones para Juan Pérez
            new Transaction
            {
                WalletId = wallets[0].Id,
                Amount = 1000.00m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new Transaction
            {
                WalletId = wallets[0].Id,
                Amount = 200.00m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new Transaction
            {
                WalletId = wallets[0].Id,
                Amount = 50.00m,
                Type = TransactionType.Debit,
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new Transaction
            {
                WalletId = wallets[0].Id,
                Amount = 350.00m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },

            // Transacciones para María García
            new Transaction
            {
                WalletId = wallets[1].Id,
                Amount = 2000.00m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-25)
            },
            new Transaction
            {
                WalletId = wallets[1].Id,
                Amount = 150.00m,
                Type = TransactionType.Debit,
                CreatedAt = DateTime.UtcNow.AddDays(-18)
            },
            new Transaction
            {
                WalletId = wallets[1].Id,
                Amount = 300.50m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-12)
            },
            new Transaction
            {
                WalletId = wallets[1].Id,
                Amount = 75.00m,
                Type = TransactionType.Debit,
                CreatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new Transaction
            {
                WalletId = wallets[1].Id,
                Amount = 125.00m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },

            // Transacciones para Carlos López
            new Transaction
            {
                WalletId = wallets[2].Id,
                Amount = 500.00m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            },
            new Transaction
            {
                WalletId = wallets[2].Id,
                Amount = 100.00m,
                Type = TransactionType.Debit,
                CreatedAt = DateTime.UtcNow.AddDays(-16)
            },
            new Transaction
            {
                WalletId = wallets[2].Id,
                Amount = 250.75m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-14)
            },
            new Transaction
            {
                WalletId = wallets[2].Id,
                Amount = 80.00m,
                Type = TransactionType.Debit,
                CreatedAt = DateTime.UtcNow.AddDays(-9)
            },
            new Transaction
            {
                WalletId = wallets[2].Id,
                Amount = 180.00m,
                Type = TransactionType.Credit,
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            },
            new Transaction
            {
                WalletId = wallets[2].Id,
                Amount = 30.00m,
                Type = TransactionType.Debit,
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            }
        };

        await context.Transactions.AddRangeAsync(transactions);
        await context.SaveChangesAsync();
    }
}