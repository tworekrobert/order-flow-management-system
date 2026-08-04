using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Infrastructure.Persistence;
using OrderFlow.Infrastructure.Security;
using OrderFlow.Infrastructure.Services;
using System.Text;

namespace OrderFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        return services;
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistence(configuration);

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        var jwtSection = configuration.GetSection("Jwt");
        var jwtIssuer = JwtConfiguration.GetRequiredIssuer(jwtSection);
        var jwtAudience = JwtConfiguration.GetRequiredAudience(jwtSection);
        var jwtSecret = JwtConfiguration.GetRequiredSecret(jwtSection);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("CanManageProducts", p => p.RequireRole("Administrator"));
            options.AddPolicy("CanManageWarehouse", p => p.RequireRole("WarehouseEmployee", "Administrator"));
            options.AddPolicy("CanViewReports", p => p.RequireRole("Manager", "Administrator"));
            options.AddPolicy("CanManageUsers", p => p.RequireRole("Administrator"));
        });

        return services;
    }
}
