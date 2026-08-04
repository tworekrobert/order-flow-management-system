using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Infrastructure.Services;
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(IApplicationDbContext db, IJwtTokenService jwtTokenService)
    {
        _db = db;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == normalizedEmail, ct))
            return Conflict("Email already registered.");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = OrderFlow.Domain.Entities.User.Register(normalizedEmail, passwordHash, UserRole.Customer);
        var customer = Customer.Create(user.Id, request.FirstName, request.LastName, request.Phone);

        _db.Users.Add(user);
        _db.Customers.Add(customer);
        _db.AuditLogs.Add(AuditLog.Record(user.Id, "CustomerRegistered", nameof(User), user.Id));
        await _db.SaveChangesAsync(ct);

        return Created("/api/users/me", new AuthResponse(_jwtTokenService.CreateToken(user), user.Id, user.Email, user.Role.ToString()));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

        if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized();

        return Ok(new AuthResponse(_jwtTokenService.CreateToken(user), user.Id, user.Email, user.Role.ToString()));
    }
}

public sealed record RegisterRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MinLength(8), MaxLength(128)] string Password,
    [Required, MaxLength(128)] string FirstName,
    [Required, MaxLength(128)] string LastName,
    [MaxLength(64)] string? Phone);

public sealed record LoginRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MaxLength(128)] string Password);

public record AuthResponse(string Token, Guid UserId, string Email, string Role);
