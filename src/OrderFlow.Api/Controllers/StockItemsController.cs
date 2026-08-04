using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/stock-items")]
[Authorize]
public class StockItemsController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public StockItemsController(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = "CanManageWarehouse")]
    public async Task<ActionResult<StockItemResponse>> GetById(Guid id, CancellationToken ct)
    {
        var stockItem = await _db.StockItems.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new KeyNotFoundException($"Stock item '{id}' not found.");

        return Ok(await ToResponseAsync(stockItem, ct));
    }

    [HttpPost]
    [Authorize(Policy = "CanManageWarehouse")]
    public async Task<ActionResult<StockItemResponse>> Create([FromBody] CreateStockItemRequest request, CancellationToken ct)
    {
        if (request.ProductId == Guid.Empty)
            throw new ArgumentException("Product id is required.", nameof(request.ProductId));
        if (request.WarehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse id is required.", nameof(request.WarehouseId));

        if (!await _db.Products.AnyAsync(p => p.Id == request.ProductId && p.IsActive, ct))
            throw new KeyNotFoundException($"Active product '{request.ProductId}' not found.");
        if (!await _db.Warehouses.AnyAsync(w => w.Id == request.WarehouseId, ct))
            throw new KeyNotFoundException($"Warehouse '{request.WarehouseId}' not found.");

        var stockItem = StockItem.Create(
            request.ProductId,
            request.WarehouseId,
            request.InitialQuantity,
            request.LowStockThreshold);

        _db.StockItems.Add(stockItem);
        _db.AuditLogs.Add(AuditLog.Record(
            _currentUser.UserId,
            "StockItemCreated",
            nameof(StockItem),
            stockItem.Id,
            JsonSerializer.Serialize(new
            {
                stockItem.ProductId,
                stockItem.WarehouseId,
                stockItem.AvailableQuantity,
                stockItem.LowStockThreshold
            })));
        await _db.SaveChangesAsync(ct);

        var response = await ToResponseAsync(stockItem, ct);
        return CreatedAtAction(nameof(GetById), new { id = stockItem.Id }, response);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Policy = "CanManageWarehouse")]
    public async Task<ActionResult<StockItemResponse>> Adjust(Guid id, [FromBody] AdjustStockRequest request, CancellationToken ct)
    {
        var stockItem = await _db.StockItems.FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new KeyNotFoundException($"Stock item '{id}' not found.");

        var previousQuantity = stockItem.AvailableQuantity;
        stockItem.AdjustAvailableQuantity(request.AvailableDelta);
        _db.AuditLogs.Add(AuditLog.Record(
            _currentUser.UserId,
            "StockAdjusted",
            nameof(StockItem),
            stockItem.Id,
            JsonSerializer.Serialize(new
            {
                PreviousAvailableQuantity = previousQuantity,
                request.AvailableDelta,
                CurrentAvailableQuantity = stockItem.AvailableQuantity
            })));
        await _db.SaveChangesAsync(ct);

        return Ok(await ToResponseAsync(stockItem, ct));
    }

    [HttpGet("low-stock")]
    [Authorize(Policy = "CanViewReports")]
    public async Task<IActionResult> LowStock(CancellationToken ct)
    {
        var items = await _db.StockItems
            .Where(s => s.AvailableQuantity <= s.LowStockThreshold)
            .Join(_db.Products, s => s.ProductId, p => p.Id, (s, p) => new StockItemResponse(
                s.Id,
                s.ProductId,
                p.Sku,
                p.Name,
                s.WarehouseId,
                s.AvailableQuantity,
                s.ReservedQuantity,
                s.LowStockThreshold,
                true))
            .ToListAsync(ct);

        return Ok(items);
    }

    private async Task<StockItemResponse> ToResponseAsync(StockItem stockItem, CancellationToken ct)
    {
        var product = await _db.Products.AsNoTracking().FirstAsync(p => p.Id == stockItem.ProductId, ct);
        return new StockItemResponse(
            stockItem.Id,
            stockItem.ProductId,
            product.Sku,
            product.Name,
            stockItem.WarehouseId,
            stockItem.AvailableQuantity,
            stockItem.ReservedQuantity,
            stockItem.LowStockThreshold,
            stockItem.IsLowStock);
    }
}

public record AdjustStockRequest(int AvailableDelta);

public sealed record CreateStockItemRequest(
    [Required] Guid ProductId,
    [Required] Guid WarehouseId,
    [Range(0, int.MaxValue)] int InitialQuantity,
    [Range(0, int.MaxValue)] int LowStockThreshold = 5);
