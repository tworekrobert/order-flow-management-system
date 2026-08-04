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

public class OrdersHappyPathTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public OrdersHappyPathTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task Customer_Can_Create_And_Complete_Order_Through_Full_Api_Flow()
    {
        var customerClient = _factory.CreateClient();
        customerClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await LoginAsync(customerClient, "customer@orderflow.local"));

        var productsResponse = await customerClient.GetAsync("/api/products?pageSize=1");
        productsResponse.EnsureSuccessStatusCode();
        var products = await ReadJsonAsync(productsResponse);
        var productId = products.GetProperty("items")[0].GetProperty("id").GetGuid();

        var createOrderResponse = await customerClient.PostAsJsonAsync("/api/orders", new
        {
            Items = new[] { new { ProductId = productId, Quantity = 1 } }
        });
        createOrderResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await ReadJsonAsync(createOrderResponse);
        var orderId = order.GetProperty("id").GetGuid();
        order.GetProperty("status").GetString().Should().Be("PendingPayment");

        var createPaymentResponse = await customerClient.PostAsJsonAsync($"/api/orders/{orderId}/payments", new
        {
            ProviderReference = $"it-{Guid.NewGuid():N}"
        });
        createPaymentResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var payment = await ReadJsonAsync(createPaymentResponse);
        var paymentId = payment.GetProperty("id").GetGuid();
        payment.GetProperty("status").GetString().Should().Be("Pending");

        var succeedPaymentResponse = await customerClient.PostAsync($"/api/payments/{paymentId}/succeed", null);
        succeedPaymentResponse.EnsureSuccessStatusCode();
        var succeededPayment = await ReadJsonAsync(succeedPaymentResponse);
        succeededPayment.GetProperty("status").GetString().Should().Be("Succeeded");

        var paidOrdersResponse = await customerClient.GetAsync("/api/orders");
        paidOrdersResponse.EnsureSuccessStatusCode();
        var paidOrders = await ReadJsonAsync(paidOrdersResponse);
        paidOrders.EnumerateArray()
            .Single(item => item.GetProperty("id").GetGuid() == orderId)
            .GetProperty("status").GetString()
            .Should().Be("Paid");

        var paidDetailsResponse = await customerClient.GetAsync($"/api/orders/{orderId}");
        paidDetailsResponse.EnsureSuccessStatusCode();
        var paidDetails = await ReadJsonAsync(paidDetailsResponse);
        paidDetails.GetProperty("status").GetString().Should().Be("Paid");
        paidDetails.GetProperty("history")
            .EnumerateArray()
            .Select(h => h.GetProperty("newStatus").GetString())
            .Should()
            .Equal("PendingPayment", "Paid");

        var warehouseClient = _factory.CreateClient();
        warehouseClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await LoginAsync(warehouseClient, "warehouse@orderflow.local"));

        var processingResponse = await warehouseClient.PostAsync($"/api/orders/{orderId}/processing", null);
        processingResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var shipResponse = await warehouseClient.PostAsync($"/api/orders/{orderId}/ship", null);
        shipResponse.EnsureSuccessStatusCode();
        var shipment = await ReadJsonAsync(shipResponse);
        var shipmentId = shipment.GetProperty("id").GetGuid();
        shipment.GetProperty("trackingNumber").GetString().Should().StartWith("OF-");

        var completeResponse = await warehouseClient.PostAsync($"/api/orders/{orderId}/complete", null);
        completeResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var shipmentDetailsResponse = await customerClient.GetAsync($"/api/shipments/{shipmentId}");
        shipmentDetailsResponse.EnsureSuccessStatusCode();
        var shipmentDetails = await ReadJsonAsync(shipmentDetailsResponse);
        shipmentDetails.GetProperty("status").GetString().Should().Be("Delivered");

        var detailsResponse = await customerClient.GetAsync($"/api/orders/{orderId}");
        detailsResponse.EnsureSuccessStatusCode();
        var details = await ReadJsonAsync(detailsResponse);

        details.GetProperty("status").GetString().Should().Be("Completed");
        details.GetProperty("history")
            .EnumerateArray()
            .Select(h => h.GetProperty("newStatus").GetString())
            .Should()
            .Equal("PendingPayment", "Paid", "Processing", "Shipped", "Completed");
    }

    [Fact]
    public async Task Failed_Payment_Cancels_Order_And_Releases_Reserved_Stock()
    {
        var (productId, stockItemId) = await SeedProductWithStockAsync(initialQuantity: 2);

        var customerClient = _factory.CreateClient();
        customerClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await LoginAsync(customerClient, "customer@orderflow.local"));

        var createOrderResponse = await customerClient.PostAsJsonAsync("/api/orders", new
        {
            Items = new[] { new { ProductId = productId, Quantity = 1 } }
        });
        createOrderResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await ReadJsonAsync(createOrderResponse);
        var orderId = order.GetProperty("id").GetGuid();

        var createPaymentResponse = await customerClient.PostAsJsonAsync($"/api/orders/{orderId}/payments", new
        {
            ProviderReference = $"failed-it-{Guid.NewGuid():N}"
        });
        createPaymentResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var payment = await ReadJsonAsync(createPaymentResponse);
        var paymentId = payment.GetProperty("id").GetGuid();

        var failPaymentResponse = await customerClient.PostAsync($"/api/payments/{paymentId}/fail", null);
        failPaymentResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var detailsResponse = await customerClient.GetAsync($"/api/orders/{orderId}");
        detailsResponse.EnsureSuccessStatusCode();
        var details = await ReadJsonAsync(detailsResponse);
        details.GetProperty("status").GetString().Should().Be("Cancelled");

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var stock = await db.StockItems.FirstAsync(s => s.Id == stockItemId);

        stock.AvailableQuantity.Should().Be(2);
        stock.ReservedQuantity.Should().Be(0);
    }

    private static async Task<string> LoginAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = DatabaseSeeder.DemoPassword
        });
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(await response.Content.ReadAsStringAsync());

        var payload = await response.Content.ReadFromJsonAsync<AuthResponse>();
        return payload!.Token;
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        await using var stream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(stream);
        return document.RootElement.Clone();
    }

    private sealed record AuthResponse(string Token);

    private async Task<(Guid ProductId, Guid StockItemId)> SeedProductWithStockAsync(int initialQuantity)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var sku = $"SKU-FAIL-PAY-{Guid.NewGuid():N}"[..28];
        var product = Product.Create(sku, "Failed Payment Test Product", "Product used by failed-payment integration test.", "Tests", new Money(49.99m));
        var warehouse = Warehouse.Create("Failed Payment Warehouse", "Test Address");
        var stockItem = StockItem.Create(product.Id, warehouse.Id, initialQuantity);

        db.Products.Add(product);
        db.Warehouses.Add(warehouse);
        db.StockItems.Add(stockItem);
        await db.SaveChangesAsync();

        return (product.Id, stockItem.Id);
    }
}
