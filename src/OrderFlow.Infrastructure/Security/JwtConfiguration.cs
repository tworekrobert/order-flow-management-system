using Microsoft.Extensions.Configuration;

namespace OrderFlow.Infrastructure.Security;

internal static class JwtConfiguration
{
    public static string GetRequiredIssuer(IConfigurationSection jwtSection) =>
        GetRequiredValue(jwtSection, "Issuer");

    public static string GetRequiredAudience(IConfigurationSection jwtSection) =>
        GetRequiredValue(jwtSection, "Audience");

    public static string GetRequiredSecret(IConfigurationSection jwtSection)
    {
        var secret = GetRequiredValue(jwtSection, "Secret");

        if (secret.Length < 32)
        {
            throw new InvalidOperationException("Jwt:Secret must contain at least 32 characters.");
        }

        return secret;
    }

    public static int GetExpiryMinutes(IConfigurationSection jwtSection)
    {
        var value = jwtSection["ExpiryMinutes"];

        if (string.IsNullOrWhiteSpace(value))
        {
            return 30;
        }

        if (!int.TryParse(value, out var expiryMinutes) || expiryMinutes <= 0)
        {
            throw new InvalidOperationException("Jwt:ExpiryMinutes must be a positive integer.");
        }

        return expiryMinutes;
    }

    private static string GetRequiredValue(IConfigurationSection jwtSection, string key)
    {
        var value = jwtSection[key];

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Jwt:{key} must be configured.");
        }

        return value;
    }
}
