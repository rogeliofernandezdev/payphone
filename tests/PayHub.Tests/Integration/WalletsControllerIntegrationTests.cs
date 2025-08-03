using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PayHub.Application.DTOs;
using PayHub.Infrastructure.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace PayHub.Tests.Integration;

public class WalletsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public WalletsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<PayHubDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add InMemory database for testing with unique name per test class
                services.AddDbContext<PayHubDbContext>(options =>
                {
                    options.UseInMemoryDatabase($"TestDb_WalletsController_{Guid.NewGuid()}");
                    options.EnableSensitiveDataLogging();
                });

                // Configure test authentication
                services.AddAuthentication("Test")
                    .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                        "Test", options => { });
                        
                // Override default authentication scheme
                services.Configure<AuthenticationOptions>(options =>
                {
                    options.DefaultAuthenticateScheme = "Test";
                    options.DefaultChallengeScheme = "Test";
                });
            });
        });

        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Initialize test data
        InitializeTestData().Wait();
    }

    private async Task InitializeTestData()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PayHubDbContext>();
        
        // Ensure database is created
        await context.Database.EnsureCreatedAsync();
        
        // Check if users already exist
        if (!await context.Users.AnyAsync())
        {
            // Create test users
            var users = new[]
            {
                new PayHub.Domain.Entities.User
                {
                    Id = 1,
                    Email = "test1@email.com",
                    PasswordHash = "hash1",
                    DocumentId = "12345678",
                    Name = "Test User 1",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new PayHub.Domain.Entities.User
                {
                    Id = 2,
                    Email = "test2@email.com",
                    PasswordHash = "hash2",
                    DocumentId = "87654321",
                    Name = "Test User 2",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new PayHub.Domain.Entities.User
                {
                    Id = 3,
                    Email = "test3@email.com",
                    PasswordHash = "hash3",
                    DocumentId = "11111111",
                    Name = "Test User 3",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new PayHub.Domain.Entities.User
                {
                    Id = 4,
                    Email = "test4@email.com",
                    PasswordHash = "hash4",
                    DocumentId = "22222222",
                    Name = "Test User 4",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new PayHub.Domain.Entities.User
                {
                    Id = 5,
                    Email = "test5@email.com",
                    PasswordHash = "hash5",
                    DocumentId = "33333333",
                    Name = "Test User 5",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new PayHub.Domain.Entities.User
                {
                    Id = 6,
                    Email = "test6@email.com",
                    PasswordHash = "hash6",
                    DocumentId = "44444444",
                    Name = "Test User 6",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new PayHub.Domain.Entities.User
                {
                    Id = 7,
                    Email = "test7@email.com",
                    PasswordHash = "hash7",
                    DocumentId = "55555555",
                    Name = "Test User 7",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };
            
            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }
     }

    [Fact]
    public async Task CreateWallet_ValidData_ShouldReturnCreated()
    {
        // Arrange
        var createWalletDto = new CreateWalletDto
        {
            UserId = 1, // Usuario autenticado
            InitialBalance = 1000
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/wallets", createWalletDto, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var wallet = await response.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);
        wallet.Should().NotBeNull();
        wallet!.UserId.Should().Be(createWalletDto.UserId);
        wallet.Balance.Should().Be(createWalletDto.InitialBalance);
    }

    [Fact]
    public async Task CreateWallet_DuplicateDocumentId_ShouldReturnConflict()
    {
        // Arrange
        var createWalletDto = new CreateWalletDto
        {
            UserId = 1, // Usuario autenticado
            InitialBalance = 500
        };

        // Create first wallet
        await _client.PostAsJsonAsync("/api/wallets", createWalletDto, _jsonOptions);

        // Act - Try to create duplicate
        var response = await _client.PostAsJsonAsync("/api/wallets", createWalletDto, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetWallet_ExistingId_ShouldReturnWallet()
    {
        // Arrange
        var createWalletDto = new CreateWalletDto
        {
            UserId = 1, // Usuario autenticado
            InitialBalance = 750
        };

        var createResponse = await _client.PostAsJsonAsync("/api/wallets", createWalletDto, _jsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdWallet = await createResponse.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);
        createdWallet.Should().NotBeNull();

        // Wait a bit to ensure the transaction is committed
        await Task.Delay(100);

        // Act
        var response = await _client.GetAsync($"/api/wallets/{createdWallet!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var wallet = await response.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);
        wallet.Should().NotBeNull();
        wallet!.Id.Should().Be(createdWallet.Id);
    }

    [Fact]
    public async Task GetWallet_NonExistingId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/wallets/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Transfer_ValidTransfer_ShouldReturnOk()
    {
        // Arrange
        var wallet1 = new CreateWalletDto
        {
            UserId = 1, // Usuario autenticado
            InitialBalance = 2000
        };

        var wallet2 = new CreateWalletDto
        {
            UserId = 1, // Usuario autenticado
            InitialBalance = 500
        };

        var response1 = await _client.PostAsJsonAsync("/api/wallets", wallet1, _jsonOptions);
        var response2 = await _client.PostAsJsonAsync("/api/wallets", wallet2, _jsonOptions);

        var createdWallet1 = await response1.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);
        var createdWallet2 = await response2.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);

        var transferDto = new TransferDto
        {
            FromWalletId = createdWallet1!.Id,
            ToWalletId = createdWallet2!.Id,
            Amount = 300
        };

        // Act
        var transferResponse = await _client.PostAsJsonAsync("/api/wallets/transfer", transferDto, _jsonOptions);

        // Assert
        transferResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify balances
        var updatedWallet1Response = await _client.GetAsync($"/api/wallets/{createdWallet1.Id}");
        var updatedWallet2Response = await _client.GetAsync($"/api/wallets/{createdWallet2.Id}");

        var updatedWallet1 = await updatedWallet1Response.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);
        var updatedWallet2 = await updatedWallet2Response.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);

        updatedWallet1!.Balance.Should().Be(1700); // 2000 - 300
        updatedWallet2!.Balance.Should().Be(800);  // 500 + 300
    }

    [Fact]
    public async Task Transfer_InsufficientBalance_ShouldReturnBadRequest()
    {
        // Arrange
        var wallet1 = new CreateWalletDto
        {
            UserId = 1, // Usuario autenticado
            InitialBalance = 100
        };

        var wallet2 = new CreateWalletDto
        {
            UserId = 1, // Usuario autenticado
            InitialBalance = 200
        };

        var response1 = await _client.PostAsJsonAsync("/api/wallets", wallet1, _jsonOptions);
        var response2 = await _client.PostAsJsonAsync("/api/wallets", wallet2, _jsonOptions);

        var createdWallet1 = await response1.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);
        var createdWallet2 = await response2.Content.ReadFromJsonAsync<WalletDto>(_jsonOptions);

        var transferDto = new TransferDto
        {
            FromWalletId = createdWallet1!.Id,
            ToWalletId = createdWallet2!.Id,
            Amount = 500 // More than available balance
        };

        // Act
        var transferResponse = await _client.PostAsJsonAsync("/api/wallets/transfer", transferDto, _jsonOptions);

        // Assert
        transferResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

public class TestAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TestAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger, UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "Test User 1"),
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Role, "User"),
                new Claim(ClaimTypes.Email, "test1@email.com")
            };

            var identity = new ClaimsIdentity(claims, "Test");
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "Test");

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }