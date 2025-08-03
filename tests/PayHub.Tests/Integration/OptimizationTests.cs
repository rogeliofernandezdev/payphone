using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PayHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using PayHub.Application.DTOs;
using FluentAssertions;
using Xunit;
using System.Net.Http.Json;
using System.Linq;

namespace PayHub.Tests.Integration;

public class OptimizationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public OptimizationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [Fact]
    public async Task GetTransactions_ShouldReturnOptimizedResults()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PayHubDbContext>();
        await context.Database.EnsureCreatedAsync();
        await DataSeeder.SeedAsync(context);

        // Login to get token
        var loginContent = new StringContent(
            JsonSerializer.Serialize(new { Email = "juan.perez@email.com", Password = "password123" }),
            Encoding.UTF8,
            "application/json");
        var loginResponse = await _client.PostAsync("/api/auth/login", loginContent);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<StandardResponseDto<dynamic>>(_jsonOptions);
        var token = ((JsonElement)loginResult!.Data).GetProperty("token").GetString();

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/transactions");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        
        // Verificar que la respuesta contiene transacciones optimizadas
        responseContent.Should().Contain("transactionId");
        responseContent.Should().Contain("amount");
        responseContent.Should().Contain("status");
    }

    [Fact]
    public async Task GetWallets_ShouldReturnOptimizedResults()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PayHubDbContext>();
        await context.Database.EnsureCreatedAsync();
        await DataSeeder.SeedAsync(context);

        // Login to get token
        var loginContent = new StringContent(
            JsonSerializer.Serialize(new { Email = "juan.perez@email.com", Password = "password123" }),
            Encoding.UTF8,
            "application/json");
        var loginResponse = await _client.PostAsync("/api/auth/login", loginContent);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<StandardResponseDto<dynamic>>(_jsonOptions);
        var token = ((JsonElement)loginResult!.Data).GetProperty("token").GetString();

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/wallets");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        
        // Verificar que la respuesta contiene billeteras optimizadas
        responseContent.Should().Contain("id");
        responseContent.Should().Contain("balance");
        responseContent.Should().Contain("userId");
    }
}