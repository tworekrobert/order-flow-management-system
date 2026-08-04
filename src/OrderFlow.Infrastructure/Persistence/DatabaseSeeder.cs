using Microsoft.EntityFrameworkCore;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public const string DemoPassword = "Pass123!";

    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(cancellationToken))
            return;

        var admin = User.Register("admin@orderflow.local", Hash(DemoPassword), UserRole.Administrator);
        var warehouse = User.Register("warehouse@orderflow.local", Hash(DemoPassword), UserRole.WarehouseEmployee);
        var manager = User.Register("manager@orderflow.local", Hash(DemoPassword), UserRole.Manager);
        var customerUser = User.Register("customer@orderflow.local", Hash(DemoPassword), UserRole.Customer);

        var customer = Customer.Create(customerUser.Id, "Demo", "Customer", "+48 500 100 200");

        var mainWarehouse = Warehouse.Create("Main Warehouse", "Wroclaw, Robotnicza 1");
        var overflowWarehouse = Warehouse.Create("Overflow Warehouse", "Wroclaw, Magazynowa 7");

        var keyboard = Product.Create("SKU-KEYBOARD-001", "Mechanical Keyboard", "Hot-swappable keyboard for developers.", "Peripherals", new Money(199.99m));
        var mouse = Product.Create("SKU-MOUSE-001", "Wireless Mouse", "Ergonomic wireless mouse.", "Peripherals", new Money(89.99m));
        var monitor = Product.Create("SKU-MONITOR-027", "27-inch Monitor", "QHD office monitor.", "Displays", new Money(899.00m));
        var dock = Product.Create("SKU-DOCK-USB-C", "USB-C Docking Station", "Docking station with HDMI and Ethernet.", "Accessories", new Money(349.50m));

        db.Users.AddRange(admin, warehouse, manager, customerUser);
        db.Customers.Add(customer);
        db.Warehouses.AddRange(mainWarehouse, overflowWarehouse);
        db.Products.AddRange(keyboard, mouse, monitor, dock);
        db.StockItems.AddRange(
            StockItem.Create(keyboard.Id, mainWarehouse.Id, initialQuantity: 15, lowStockThreshold: 3),
            StockItem.Create(mouse.Id, mainWarehouse.Id, initialQuantity: 25, lowStockThreshold: 5),
            StockItem.Create(monitor.Id, mainWarehouse.Id, initialQuantity: 7, lowStockThreshold: 2),
            StockItem.Create(dock.Id, overflowWarehouse.Id, initialQuantity: 4, lowStockThreshold: 2));

        await db.SaveChangesAsync(cancellationToken);
    }

    private static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
}
