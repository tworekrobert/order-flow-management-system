using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OrderFlow.Infrastructure.Services;

public interface IJwtTokenService
{
    string CreateToken(User user);
}

/// <summary>
/// Issues short-lived JWTs. The signing secret is supplied by environment-specific configuration.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration) => _configuration = configuration;

    public string CreateToken(User user)
    {
        var section = _configuration.GetSection("Jwt");
        var issuer = JwtConfiguration.GetRequiredIssuer(section);
        var audience = JwtConfiguration.GetRequiredAudience(section);
        var expiryMinutes = JwtConfiguration.GetExpiryMinutes(section);
        var jwtSecret = JwtConfiguration.GetRequiredSecret(section);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
