using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.ValueObjects;
using OrderFlow.Infrastructure.Persistence;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace OrderFlow.IntegrationTests;

public class PortfolioReadinessTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public PortfolioReadinessTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task Registration_Creates_Authenticated_Customer_Profile()
    {
        var client = _factory.CreateClient();
        var email = $"PORTFOLIO-{Guid.NewGuid():N}@example.com";

        var response = await client.PostAsJsonAsync("/api/auth/register", new
        {
            Email = email,
            Password = "StrongPass123!",
            FirstName = "Anna",
            LastName = "Kowalska",
            Phone = "+48 500 600 700"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        auth.Should().NotBeNull();
        auth!.Email.Should().Be(email.ToLowerInvariant());
        auth.Role.Should().Be("Customer");

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        var profileResponse = await client.GetAsync("/api/users/me");

        profileResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var profile = await ReadJsonAsync(profileResponse);
        profile.GetProperty("email").GetString().Should().Be(email.ToLowerInvariant());
        profile.GetProperty("customer").GetProperty("firstName").GetString().Should().Be("Anna");
    }

    [Fact]
    public async Task Customer_Cannot_Read_Another_Customers_Order()
    {
        var ownerClient = await CreateAuthenticatedClientAsync("customer@orderflow.local");
        var productId = await GetFirstProductIdAsync(ownerClient);
        var orderId = await CreateOrderAsync(ownerClient, productId);

        var otherClient = _factory.CreateClient();
        var otherEmail = $"other-{Guid.NewGuid():N}@example.com";
        var registerResponse = await otherClient.PostAsJsonAsync("/api/auth/register", new
        {
            Email = otherEmail,
            Password = "StrongPass123!",
            FirstName = "Other",
            LastName = "Customer"
        });
        registerResponse.EnsureSuccessStatusCode();
        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        otherClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var response = await otherClient.GetAsync($"/api/orders/{orderId}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Multi_Line_Order_Rolls_Back_All_Reservations_When_One_Line_Has_No_Stock()
    {
        var (availableProductId, unavailableProductId, availableStockItemId) = await SeedRollbackScenarioAsync();
        var client = await CreateAuthenticatedClientAsync("customer@orderflow.local");

        var response = await client.PostAsJsonAsync("/api/orders", new
        {
            Items = new[]
            {
                new { ProductId = availableProductId, Quantity = 1 },
                new { ProductId = unavailableProductId, Quantity = 1 }
            }
        });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var stock = await db.StockItems.AsNoTracking().FirstAsync(item => item.Id == availableStockItemId);
        stock.AvailableQuantity.Should().Be(3);
        stock.ReservedQuantity.Should().Be(0);
    }

    [Fact]
    public async Task Repeating_Refund_Is_A_NoOp_And_Produces_One_Outbox_Message()
    {
        var customerClient = await CreateAuthenticatedClientAsync("customer@orderflow.local");
        var (productId, stockItemId) = await SeedProductWithStockAsync(initialQuantity: 2);
        var orderId = await CreateOrderAsync(customerClient, productId);
        var providerReference = $"refund-{Guid.NewGuid():N}";

        var paymentResponse = await customerClient.PostAsJsonAsync($"/api/orders/{orderId}/payments", new
        {
            ProviderReference = providerReference
        });
        paymentResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var payment = await ReadJsonAsync(paymentResponse);
        var paymentId = payment.GetProperty("id").GetGuid();

        var succeedResponse = await customerClient.PostAsync($"/api/payments/{paymentId}/succeed", null);
        succeedResponse.EnsureSuccessStatusCode();

        var managerClient = await CreateAuthenticatedClientAsync("manager@orderflow.local");
        var firstRefund = await managerClient.PostAsync($"/api/payments/{paymentId}/refund", null);
        var repeatedRefund = await managerClient.PostAsync($"/api/payments/{paymentId}/refund", null);

        firstRefund.StatusCode.Should().Be(HttpStatusCode.OK);
        repeatedRefund.StatusCode.Should().Be(HttpStatusCode.OK);

        var repeatedPayload = await ReadJsonAsync(repeatedRefund);
        repeatedPayload.GetProperty("status").GetString().Should().Be("Refunded");

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var refundMessages = await db.OutboxMessages
            .AsNoTracking()
            .CountAsync(message => message.Type == "PaymentRefunded" && message.Payload.Contains(paymentId.ToString()));
        refundMessages.Should().Be(1);

        var stock = await db.StockItems.AsNoTracking().SingleAsync(item => item.Id == stockItemId);
        stock.AvailableQuantity.Should().Be(2);
        stock.ReservedQuantity.Should().Be(0);
    }

    [Fact]
    public async Task Administrator_Creates_Product_And_Initial_Stock_Atomically()
    {
        var adminClient = await CreateAuthenticatedClientAsync("admin@orderflow.local");
        var warehousesResponse = await adminClient.GetAsync("/api/warehouses");
        warehousesResponse.EnsureSuccessStatusCode();
        var warehouses = await ReadJsonAsync(warehousesResponse);
        var warehouseId = warehouses[0].GetProperty("id").GetGuid();
        var sku = $"ATOMIC-{Guid.NewGuid():N}";
        var normalizedSku = sku.ToUpperInvariant();

        var response = await adminClient.PostAsJsonAsync("/api/products", new
        {
            Sku = sku,
            Name = "Atomic product",
            Description = "Created together with its initial stock.",
            Category = "Tests",
            Price = 49.99m,
            WarehouseId = warehouseId,
            InitialQuantity = 6,
            LowStockThreshold = 2
        });

        var responseBody = await response.Content.ReadAsStringAsync();
        response.StatusCode.Should().Be(HttpStatusCode.Created, $"API returned: {responseBody}");
        var payload = await ReadJsonAsync(response);
        payload.GetProperty("sku").GetString().Should().Be(normalizedSku);
        payload.GetProperty("availableQuantity").GetInt32().Should().Be(6);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var product = await db.Products.AsNoTracking().SingleAsync(item => item.Sku == normalizedSku);
        var stock = await db.StockItems.AsNoTracking().SingleAsync(item => item.ProductId == product.Id);
        stock.WarehouseId.Should().Be(warehouseId);
        stock.AvailableQuantity.Should().Be(6);
        stock.LowStockThreshold.Should().Be(2);

        (await db.AuditLogs.AsNoTracking().CountAsync(item => item.EntityId == product.Id && item.Action == "ProductCreated"))
            .Should().Be(1);
        (await db.AuditLogs.AsNoTracking().CountAsync(item => item.EntityId == stock.Id && item.Action == "StockItemCreated"))
            .Should().Be(1);
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync(string email)
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = DatabaseSeeder.DemoPassword
        });
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
        return client;
    }

    private static async Task<Guid> GetFirstProductIdAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/products?pageSize=1");
        response.EnsureSuccessStatusCode();
        var payload = await ReadJsonAsync(response);
        return payload.GetProperty("items")[0].GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateOrderAsync(HttpClient client, Guid productId)
    {
        var response = await client.PostAsJsonAsync("/api/orders", new
        {
            Items = new[] { new { ProductId = productId, Quantity = 1 } }
        });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await ReadJsonAsync(response)).GetProperty("id").GetGuid();
    }

    private async Task<(Guid AvailableProductId, Guid UnavailableProductId, Guid AvailableStockItemId)> SeedRollbackScenarioAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var suffix = Guid.NewGuid().ToString("N")[..8];
        var availableProduct = Product.Create($"ROLLBACK-A-{suffix}", "Available test product", "Rollback test.", "Tests", new Money(10m));
        var unavailableProduct = Product.Create($"ROLLBACK-B-{suffix}", "Unavailable test product", "Rollback test.", "Tests", new Money(20m));
        var warehouse = Warehouse.Create($"Rollback warehouse {suffix}", "Test address");
        var availableStock = StockItem.Create(availableProduct.Id, warehouse.Id, initialQuantity: 3);
        var unavailableStock = StockItem.Create(unavailableProduct.Id, warehouse.Id, initialQuantity: 0);

        db.Products.AddRange(availableProduct, unavailableProduct);
        db.Warehouses.Add(warehouse);
        db.StockItems.AddRange(availableStock, unavailableStock);
        await db.SaveChangesAsync();

        return (availableProduct.Id, unavailableProduct.Id, availableStock.Id);
    }

    private async Task<(Guid ProductId, Guid StockItemId)> SeedProductWithStockAsync(int initialQuantity)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var suffix = Guid.NewGuid().ToString("N")[..8];
        var product = Product.Create($"REFUND-{suffix}", "Refund test product", "Refund stock-release test.", "Tests", new Money(30m));
        var warehouse = Warehouse.Create($"Refund warehouse {suffix}", "Test address");
        var stockItem = StockItem.Create(product.Id, warehouse.Id, initialQuantity);

        db.Products.Add(product);
        db.Warehouses.Add(warehouse);
        db.StockItems.Add(stockItem);
        await db.SaveChangesAsync();

        return (product.Id, stockItem.Id);
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        await using var stream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(stream);
        return document.RootElement.Clone();
    }

    private sealed record AuthResponse(string Token, Guid UserId, string Email, string Role);
}
