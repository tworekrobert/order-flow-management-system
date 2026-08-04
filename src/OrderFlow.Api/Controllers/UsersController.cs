using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public UsersController(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("Current user id claim is missing.");
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new KeyNotFoundException($"User '{userId}' not found.");

        var customer = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.UserId == user.Id, ct);

        return Ok(new
        {
            user.Id,
            user.Email,
            Role = user.Role.ToString(),
            user.IsActive,
            Customer = customer is null ? null : new
            {
                customer.Id,
                customer.FirstName,
                customer.LastName,
                customer.Phone
            }
        });
    }

    [HttpPatch("me/password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("Current user id claim is missing.");
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new KeyNotFoundException($"User '{userId}' not found.");

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            ModelState.AddModelError(nameof(request.CurrentPassword), "Current password is incorrect.");
            return ValidationProblem(ModelState);
        }

        if (request.CurrentPassword == request.NewPassword)
        {
            ModelState.AddModelError(nameof(request.NewPassword), "New password must be different from the current password.");
            return ValidationProblem(ModelState);
        }

        user.ChangePassword(BCrypt.Net.BCrypt.HashPassword(request.NewPassword));
        _db.AuditLogs.Add(AuditLog.Record(user.Id, "PasswordChanged", nameof(User), user.Id));
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpGet]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var users = await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .Select(u => new { u.Id, u.Email, Role = u.Role.ToString(), u.IsActive })
            .ToListAsync(ct);

        return Ok(users);
    }

    [HttpPatch("{id:guid}/role")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> ChangeRole(Guid id, [FromBody] ChangeRoleRequest request, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new KeyNotFoundException($"User '{id}' not found.");

        if (_currentUser.UserId == id)
            throw new BusinessRuleException("Administrators cannot change their own role.");

        if (!Enum.TryParse<UserRole>(request.Role, ignoreCase: true, out var role))
            return BadRequest($"Unknown role '{request.Role}'.");

        var previousRole = user.Role;
        user.ChangeRole(role);
        _db.AuditLogs.Add(AuditLog.Record(
            _currentUser.UserId,
            "UserRoleChanged",
            nameof(User),
            user.Id,
            JsonSerializer.Serialize(new { PreviousRole = previousRole.ToString(), CurrentRole = role.ToString() })));
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new KeyNotFoundException($"User '{id}' not found.");

        if (_currentUser.UserId == id)
            throw new BusinessRuleException("Administrators cannot deactivate their own account.");

        user.Deactivate();
        _db.AuditLogs.Add(AuditLog.Record(
            _currentUser.UserId,
            "UserDeactivated",
            nameof(User),
            user.Id,
            JsonSerializer.Serialize(new { user.Email })));
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}

public sealed record ChangeRoleRequest([Required, MaxLength(64)] string Role);

public sealed record ChangePasswordRequest(
    [Required, MaxLength(128)] string CurrentPassword,
    [Required, MinLength(8), MaxLength(128)] string NewPassword);
