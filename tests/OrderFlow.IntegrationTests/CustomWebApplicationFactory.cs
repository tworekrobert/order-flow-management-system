using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using System.Linq;
using Xunit;

namespace OrderFlow.IntegrationTests;

/// <summary>
/// Spins up a real, disposable PostgreSQL container per test run (Testcontainers) so
/// integration tests exercise actual EF Core + Npgsql concurrency behavior rather than
/// an in-memory provider that can't reproduce DbUpdateConcurrencyException realistically.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string TestJwtSecret = "integration-test-jwt-secret-change-me-32-chars";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("orderflow_test")
        .WithUsername("orderflow")
        .WithPassword("orderflow")
        .Build();

    public CustomWebApplicationFactory()
    {
        // Minimal hosting reads Jwt configuration while Program.cs registers services,
        // before WebApplicationFactory's ConfigureAppConfiguration hook is applied.
        Environment.SetEnvironmentVariable("Jwt__Secret", TestJwtSecret);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = _postgres.GetConnectionString(),
                ["Database:ApplyMigrations"] = "false",
                ["Database:SeedDemoData"] = "false",
                ["Jwt:Issuer"] = "OrderFlow",
                ["Jwt:Audience"] = "OrderFlowClients",
                ["Jwt:Secret"] = TestJwtSecret,
                ["Jwt:ExpiryMinutes"] = "30"
            });
        });

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor is not null) services.Remove(descriptor);

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(_postgres.GetConnectionString()));
        });
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
        await DatabaseSeeder.SeedAsync(db);
    }

    public new async Task DisposeAsync() => await _postgres.DisposeAsync();
}
