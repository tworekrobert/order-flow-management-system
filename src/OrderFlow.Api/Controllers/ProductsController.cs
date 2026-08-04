using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ProductsController(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? category = null,
        [FromQuery] string sortBy = "name",
        [FromQuery] string sortDirection = "asc",
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Products.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalized = search.Trim().ToLowerInvariant();
            query = query.Where(p =>
                p.Name.ToLower().Contains(normalized) ||
                p.Sku.ToLower().Contains(normalized));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCategory = category.Trim().ToLowerInvariant();
            query = query.Where(p => p.Category.ToLower() == normalizedCategory);
        }

        var descending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        query = sortBy.Trim().ToLowerInvariant() switch
        {
            "sku" => descending ? query.OrderByDescending(p => p.Sku) : query.OrderBy(p => p.Sku),
            "category" => descending ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
            "createdat" => descending ? query.OrderByDescending(p => p.CreatedAtUtc) : query.OrderBy(p => p.CreatedAtUtc),
            _ => descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name)
        };

        var total = await query.CountAsync(ct);
        var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var productIds = products.Select(p => p.Id).ToList();
        var stockByProductId = await _db.StockItems
            .Where(s => productIds.Contains(s.ProductId))
            .GroupBy(s => s.ProductId)
            .Select(g => new { ProductId = g.Key, AvailableQuantity = g.Sum(s => s.AvailableQuantity) })
            .ToDictionaryAsync(x => x.ProductId, x => x.AvailableQuantity, ct);

        var items = products
            .Select(p => ToResponse(p, stockByProductId.GetValueOrDefault(p.Id)))
            .ToList();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken ct)
    {
        var product = await _db.Products
            .Where(p => p.Id == id && p.IsActive)
            .FirstOrDefaultAsync(ct);

        if (product is null)
            return NotFound();

        var availableQuantity = await GetAvailableQuantityAsync(product.Id, ct);
        return Ok(ToResponse(product, availableQuantity));
    }

    [HttpPost]
    [Authorize(Policy = "CanManageProducts")]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        if (request.WarehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse id cannot be empty.", nameof(request.WarehouseId));
        if (!request.WarehouseId.HasValue && request.InitialQuantity > 0)
            throw new ArgumentException("Warehouse id is required when initial stock is greater than zero.", nameof(request.WarehouseId));
        if (request.WarehouseId.HasValue && !await _db.Warehouses.AnyAsync(w => w.Id == request.WarehouseId.Value, ct))
            throw new KeyNotFoundException($"Warehouse '{request.WarehouseId}' not found.");

        var product = Product.Create(request.Sku, request.Name, request.Description, request.Category, new Money(request.Price));
        _db.Products.Add(product);
        _db.AuditLogs.Add(AuditLog.Record(
            _currentUser.UserId,
            "ProductCreated",
            nameof(Product),
            product.Id,
            JsonSerializer.Serialize(new { product.Sku, product.Name, Price = product.Price.Amount })));

        if (request.WarehouseId.HasValue)
        {
            var stockItem = StockItem.Create(
                product.Id,
                request.WarehouseId.Value,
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
        }

        await _db.SaveChangesAsync(ct);

        var response = ToResponse(product, request.WarehouseId.HasValue ? request.InitialQuantity : 0);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "CanManageProducts")]
    public async Task<ActionResult<ProductResponse>> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new KeyNotFoundException($"Product '{id}' not found.");

        var previous = new { product.Name, product.Description, product.Category, Price = product.Price.Amount };
        product.UpdateDetails(request.Name, request.Description, request.Category, new Money(request.Price));
        _db.AuditLogs.Add(AuditLog.Record(
            _currentUser.UserId,
            "ProductUpdated",
            nameof(Product),
            product.Id,
            JsonSerializer.Serialize(new
            {
                Previous = previous,
                Current = new { product.Name, product.Description, product.Category, Price = product.Price.Amount }
            })));
        await _db.SaveChangesAsync(ct);

        var availableQuantity = await GetAvailableQuantityAsync(product.Id, ct);
        return Ok(ToResponse(product, availableQuantity));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "CanManageProducts")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new KeyNotFoundException($"Product '{id}' not found.");

        product.Deactivate();
        _db.AuditLogs.Add(AuditLog.Record(
            _currentUser.UserId,
            "ProductDeactivated",
            nameof(Product),
            product.Id,
            JsonSerializer.Serialize(new { product.Sku, product.Name })));
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<int> GetAvailableQuantityAsync(Guid productId, CancellationToken ct)
        => await _db.StockItems
            .Where(s => s.ProductId == productId)
            .SumAsync(s => (int?)s.AvailableQuantity, ct) ?? 0;

    private static ProductResponse ToResponse(Product product, int availableQuantity) => new(
        product.Id,
        product.Sku,
        product.Name,
        product.Description,
        product.Category,
        product.Price.Amount,
        product.IsActive,
        availableQuantity,
        availableQuantity > 0);
}

public record ProductResponse(Guid Id, string Sku, string Name, string? Description, string Category, decimal Price, bool IsActive, int AvailableQuantity, bool IsInStock);
public sealed record CreateProductRequest(
    [Required, MaxLength(64)] string Sku,
    [Required, MaxLength(256)] string Name,
    [MaxLength(2048)] string? Description,
    [Required, MaxLength(128)] string Category,
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true)] decimal Price,
    Guid? WarehouseId = null,
    [Range(0, int.MaxValue)] int InitialQuantity = 0,
    [Range(0, int.MaxValue)] int LowStockThreshold = 5);

public sealed record UpdateProductRequest(
    [Required, MaxLength(256)] string Name,
    [MaxLength(2048)] string? Description,
    [Required, MaxLength(128)] string Category,
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true)] decimal Price);
