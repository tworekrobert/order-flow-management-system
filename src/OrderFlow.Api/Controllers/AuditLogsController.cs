using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/audit-logs")]
[Authorize(Roles = "Administrator")]
public sealed class AuditLogsController : ControllerBase
{
    private readonly IApplicationDbContext _db;

    public AuditLogsController(IApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? action = null,
        [FromQuery] string? entityType = null,
        [FromQuery] DateTime? fromUtc = null,
        [FromQuery] DateTime? toUtc = null,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.AuditLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(entry => entry.Action == action.Trim());
        if (!string.IsNullOrWhiteSpace(entityType))
            query = query.Where(entry => entry.EntityType == entityType.Trim());
        if (fromUtc.HasValue)
            query = query.Where(entry => entry.TimestampUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(entry => entry.TimestampUtc <= toUtc.Value);

        var total = await query.CountAsync(ct);
        var entries = await query
            .OrderByDescending(entry => entry.TimestampUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var userIds = entries
            .Where(entry => entry.UserId.HasValue)
            .Select(entry => entry.UserId!.Value)
            .Distinct()
            .ToList();
        var users = await _db.Users
            .AsNoTracking()
            .Where(user => userIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, user => user.Email, ct);

        var items = entries.Select(entry => new AuditLogResponse(
            entry.Id,
            entry.UserId,
            entry.UserId.HasValue ? users.GetValueOrDefault(entry.UserId.Value) : null,
            entry.Action,
            entry.EntityType,
            entry.EntityId,
            entry.TimestampUtc,
            entry.Metadata));

        return Ok(new { total, page, pageSize, items });
    }
}

public sealed record AuditLogResponse(
    Guid Id,
    Guid? UserId,
    string? UserEmail,
    string Action,
    string EntityType,
    Guid EntityId,
    DateTime TimestampUtc,
    string? Metadata);
