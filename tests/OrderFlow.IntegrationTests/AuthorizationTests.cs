using FluentAssertions;
using OrderFlow.Infrastructure.Persistence;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace OrderFlow.IntegrationTests;

public class AuthorizationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthorizationTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task Manager_Can_View_Low_Stock_Report_Without_Warehouse_Role()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await LoginAsync(client, "manager@orderflow.local"));

        var response = await client.GetAsync("/api/stock-items/low-stock");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Warehouse_Employee_Can_Read_Stock_Sorted_By_Product_Name()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await LoginAsync(client, "warehouse@orderflow.local"));

        var warehousesResponse = await client.GetAsync("/api/warehouses");
        warehousesResponse.EnsureSuccessStatusCode();
        var warehouses = await ReadJsonAsync(warehousesResponse);
        var warehouseId = warehouses.EnumerateArray().First().GetProperty("id").GetGuid();

        var stockResponse = await client.GetAsync($"/api/warehouses/{warehouseId}/stock");

        stockResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var stock = await ReadJsonAsync(stockResponse);
        stock.EnumerateArray()
            .Select(item => item.GetProperty("productName").GetString())
            .Should()
            .BeInAscendingOrder();
    }

    private static async Task<string> LoginAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = DatabaseSeeder.DemoPassword
        });
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<AuthResponse>();
        return payload!.Token;
    }

    private sealed record AuthResponse(string Token);

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        await using var stream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(stream);
        return document.RootElement.Clone();
    }
}
