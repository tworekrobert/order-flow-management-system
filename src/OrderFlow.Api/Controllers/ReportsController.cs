using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Policy = "CanViewReports")]
public class ReportsController : ControllerBase
{
    private readonly IApplicationDbContext _db;

    public ReportsController(IApplicationDbContext db) => _db = db;

    [HttpGet("orders-by-status")]
    public async Task<IActionResult> OrdersByStatus(CancellationToken ct)
    {
        var rows = await _db.Orders
            .AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
            .ToListAsync(ct);

        return Ok(rows);
    }

    [HttpGet("sales")]
    public async Task<IActionResult> Sales([FromQuery] DateTime? fromUtc = null, [FromQuery] DateTime? toUtc = null, CancellationToken ct = default)
    {
        var query = _db.Orders
            .AsNoTracking()
            .Where(o => o.Status == OrderStatus.Completed || o.Status == OrderStatus.Shipped || o.Status == OrderStatus.Processing || o.Status == OrderStatus.Paid);

        if (fromUtc.HasValue)
            query = query.Where(o => o.CreatedAtUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(o => o.CreatedAtUtc <= toUtc.Value);

        var orders = await query.Include(o => o.Items).ToListAsync(ct);
        var total = orders.Sum(o => o.TotalAmount.Amount);

        return Ok(new { TotalSales = total, OrderCount = orders.Count });
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> TopProducts(CancellationToken ct)
    {
        var orders = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Refunded)
            .ToListAsync(ct);

        var rows = orders
            .SelectMany(o => o.Items)
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(i => i.Quantity), Revenue = g.Sum(i => i.Quantity * i.UnitPrice.Amount) })
            .OrderByDescending(x => x.Quantity)
            .Take(10)
            .ToList();

        var productIds = rows.Select(r => r.ProductId).ToList();
        var products = await _db.Products.AsNoTracking().Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        return Ok(rows.Select(r => new
        {
            r.ProductId,
            Sku = products.TryGetValue(r.ProductId, out var p) ? p.Sku : null,
            Name = products.TryGetValue(r.ProductId, out p) ? p.Name : null,
            r.Quantity,
            r.Revenue
        }));
    }

    [HttpGet("average-fulfilment-time")]
    public async Task<IActionResult> AverageFulfilmentTime(CancellationToken ct)
    {
        var payments = await _db.Payments
            .AsNoTracking()
            .Where(p => p.ConfirmedAtUtc != null)
            .Select(p => new { p.OrderId, p.ConfirmedAtUtc })
            .ToListAsync(ct);

        var shipments = await _db.Shipments
            .AsNoTracking()
            .Where(s => s.ShippedAtUtc != null)
            .Select(s => new { s.OrderId, s.ShippedAtUtc })
            .ToListAsync(ct);

        var durations = payments
            .Join(shipments, p => p.OrderId, s => s.OrderId, (p, s) => s.ShippedAtUtc!.Value - p.ConfirmedAtUtc!.Value)
            .Where(duration => duration.TotalSeconds >= 0)
            .ToList();

        if (durations.Count == 0)
            return Ok(new { OrderCount = 0, AverageMinutes = 0d });

        return Ok(new
        {
            OrderCount = durations.Count,
            AverageMinutes = durations.Average(d => d.TotalMinutes)
        });
    }
}
