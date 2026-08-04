using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/warehouses")]
[Authorize(Policy = "CanManageWarehouse")]
public class WarehousesController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public WarehousesController(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var warehouses = await _db.Warehouses
            .AsNoTracking()
            .OrderBy(w => w.Name)
            .Select(w => new WarehouseResponse(w.Id, w.Name, w.Address))
            .ToListAsync(ct);

        return Ok(warehouses);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<WarehouseResponse>> Create([FromBody] CreateWarehouseRequest request, CancellationToken ct)
    {
        var warehouse = Warehouse.Create(request.Name, request.Address);
        _db.Warehouses.Add(warehouse);
        _db.AuditLogs.Add(AuditLog.Record(
            _currentUser.UserId,
            "WarehouseCreated",
            nameof(Warehouse),
            warehouse.Id,
            JsonSerializer.Serialize(new { warehouse.Name, warehouse.Address })));
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetStock), new { id = warehouse.Id }, new WarehouseResponse(warehouse.Id, warehouse.Name, warehouse.Address));
    }

    [HttpGet("{id:guid}/stock")]
    public async Task<IActionResult> GetStock(Guid id, CancellationToken ct)
    {
        if (!await _db.Warehouses.AnyAsync(w => w.Id == id, ct))
            throw new KeyNotFoundException($"Warehouse '{id}' not found.");

        var stock = await _db.StockItems
            .AsNoTracking()
            .Where(s => s.WarehouseId == id)
            .Join(_db.Products.AsNoTracking(), s => s.ProductId, p => p.Id, (s, p) => new { Stock = s, Product = p })
            .OrderBy(row => row.Product.Name)
            .Select(row => new StockItemResponse(
                row.Stock.Id,
                row.Stock.ProductId,
                row.Product.Sku,
                row.Product.Name,
                row.Stock.WarehouseId,
                row.Stock.AvailableQuantity,
                row.Stock.ReservedQuantity,
                row.Stock.LowStockThreshold,
                row.Stock.IsLowStock))
            .ToListAsync(ct);

        return Ok(stock);
    }
}

public record WarehouseResponse(Guid Id, string Name, string Address);
public sealed record CreateWarehouseRequest(
    [Required, MaxLength(256)] string Name,
    [Required, MaxLength(512)] string Address);
public record StockItemResponse(Guid Id, Guid ProductId, string Sku, string ProductName, Guid WarehouseId, int AvailableQuantity, int ReservedQuantity, int LowStockThreshold, bool IsLowStock);
