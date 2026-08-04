using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Application.Orders.DTOs;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.ValueObjects;
using OrderFlow.Infrastructure.Persistence;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace OrderFlow.IntegrationTests;

/// <summary>
/// Exercises two requests racing for the last unit of a product. Exactly one must get
/// 201 Created, the other 409 Conflict,
/// and stock must never go negative.
/// </summary>
public class OrdersConcurrencyTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public OrdersConcurrencyTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task Two_Parallel_Orders_For_Last_Unit_Only_One_Succeeds()
    {
        var productId = await SeedProductWithSingleUnitStockAsync();

        var client1 = _factory.CreateClient();
        var client2 = _factory.CreateClient();
        var token = await LoginAsCustomerAsync(client1);
        client1.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client2.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new
        {
            Items = new[] { new { ProductId = productId, Quantity = 1 } }
        };

        var task1 = client1.PostAsJsonAsync("/api/orders", request);
        var task2 = client2.PostAsJsonAsync("/api/orders", request);

        var responses = await Task.WhenAll(task1, task2);

        responses.Count(r => r.StatusCode == HttpStatusCode.Created).Should().Be(1);
        responses.Count(r => r.StatusCode == HttpStatusCode.Conflict).Should().Be(1);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var stockItem = await db.StockItems.FirstAsync(s => s.ProductId == productId);

        stockItem.AvailableQuantity.Should().Be(0);
        stockItem.ReservedQuantity.Should().Be(1);
    }

    [Fact]
    public async Task Cancel_Releases_Reservation_To_The_Same_StockItem_That_Was_Reserved()
    {
        var (productId, firstStockItemId, reservedStockItemId) = await SeedProductInTwoWarehousesAsync();

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await LoginAsCustomerAsync(client));

        var createResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            Items = new[] { new { ProductId = productId, Quantity = 2 } }
        });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await ReadJsonAsync(createResponse);
        var orderId = created.GetProperty("id").GetGuid();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var firstStock = await db.StockItems.FirstAsync(s => s.Id == firstStockItemId);
            var reservedStock = await db.StockItems.FirstAsync(s => s.Id == reservedStockItemId);

            firstStock.AvailableQuantity.Should().Be(1);
            firstStock.ReservedQuantity.Should().Be(0);
            reservedStock.AvailableQuantity.Should().Be(3);
            reservedStock.ReservedQuantity.Should().Be(2);
        }

        var cancelResponse = await client.PostAsync($"/api/orders/{orderId}/cancel", null);
        cancelResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var firstStock = await db.StockItems.FirstAsync(s => s.Id == firstStockItemId);
            var reservedStock = await db.StockItems.FirstAsync(s => s.Id == reservedStockItemId);

            firstStock.AvailableQuantity.Should().Be(1);
            firstStock.ReservedQuantity.Should().Be(0);
            reservedStock.AvailableQuantity.Should().Be(5);
            reservedStock.ReservedQuantity.Should().Be(0);
        }
    }

    private async Task<Guid> SeedProductWithSingleUnitStockAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var sku = $"SKU-LAST-UNIT-{Guid.NewGuid():N}"[..28];
        var product = Product.Create(sku, "Last Unit Test Product", "Product used by concurrency integration test.", "Tests", new Money(19.99m));
        var warehouse = Warehouse.Create("Main", "Test Address");
        var stockItem = StockItem.Create(product.Id, warehouse.Id, initialQuantity: 1);

        db.Products.Add(product);
        db.Warehouses.Add(warehouse);
        db.StockItems.Add(stockItem);
        await db.SaveChangesAsync();

        return product.Id;
    }

    private async Task<(Guid ProductId, Guid FirstStockItemId, Guid ReservedStockItemId)> SeedProductInTwoWarehousesAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var sku = $"SKU-MULTI-WH-{Guid.NewGuid():N}"[..28];
        var product = Product.Create(sku, "Multi Warehouse Test Product", "Product used by stock-item reservation regression test.", "Tests", new Money(15m));
        var firstWarehouse = Warehouse.Create("First Warehouse", "Test Address 1");
        var secondWarehouse = Warehouse.Create("Second Warehouse", "Test Address 2");
        var firstStockItem = StockItem.Create(product.Id, firstWarehouse.Id, initialQuantity: 1);
        var secondStockItem = StockItem.Create(product.Id, secondWarehouse.Id, initialQuantity: 5);

        db.Products.Add(product);
        db.Warehouses.AddRange(firstWarehouse, secondWarehouse);
        db.StockItems.AddRange(firstStockItem, secondStockItem);
        await db.SaveChangesAsync();

        return (product.Id, firstStockItem.Id, secondStockItem.Id);
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        await using var stream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(stream);
        return document.RootElement.Clone();
    }

    private static async Task<string> LoginAsCustomerAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = "customer@orderflow.local",
            Password = DatabaseSeeder.DemoPassword
        });
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(await response.Content.ReadAsStringAsync());

        var payload = await response.Content.ReadFromJsonAsync<AuthResponse>();
        return payload!.Token;
    }

    private sealed record AuthResponse(string Token);
}
