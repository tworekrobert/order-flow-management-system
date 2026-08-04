using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Infrastructure.Persistence.Configurations;

public class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("StockItems");
        builder.HasKey(s => s.Id);

        builder.HasIndex(s => new { s.ProductId, s.WarehouseId }).IsUnique();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(s => s.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(s => s.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.AvailableQuantity).IsRequired();
        builder.Property(s => s.ReservedQuantity).IsRequired();
        builder.Property(s => s.LowStockThreshold).IsRequired();

        builder.ToTable(t => t.HasCheckConstraint("CK_StockItems_AvailableQuantity_NonNegative", "\"AvailableQuantity\" >= 0"));
        builder.ToTable(t => t.HasCheckConstraint("CK_StockItems_ReservedQuantity_NonNegative", "\"ReservedQuantity\" >= 0"));
        builder.ToTable(t => t.HasCheckConstraint("CK_StockItems_LowStockThreshold_NonNegative", "\"LowStockThreshold\" >= 0"));

        // Postgres system column used as the optimistic-concurrency token: any concurrent
        // UPDATE to the same row bumps xmin, so a second writer's SaveChanges() throws
        // DbUpdateConcurrencyException instead of silently overwriting the reservation.
        builder.Property<uint>("xmin")
            .IsRowVersion()
            .HasColumnName("xmin")
            .HasColumnType("xid");
    }
}
