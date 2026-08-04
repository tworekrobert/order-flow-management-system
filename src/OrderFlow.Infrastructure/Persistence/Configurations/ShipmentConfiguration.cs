using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Infrastructure.Persistence.Configurations;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Status).HasConversion<string>().IsRequired().HasMaxLength(32);
        builder.Property(s => s.TrackingNumber).IsRequired().HasMaxLength(128);
        builder.HasIndex(s => s.TrackingNumber).IsUnique();
        builder.HasIndex(s => s.OrderId);

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(s => s.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
