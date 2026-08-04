using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Status).HasConversion<string>().IsRequired().HasMaxLength(32);
        builder.Property(p => p.ProviderReference).IsRequired().HasMaxLength(128);
        builder.HasIndex(p => p.ProviderReference).IsUnique();
        builder.HasIndex(p => p.OrderId);

        builder.Property(p => p.Amount)
            .HasConversion(money => money.Amount, amount => new Money(amount))
            .HasColumnName("Amount")
            .HasColumnType("numeric(18,2)");

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable(t => t.HasCheckConstraint("CK_Payments_Amount_NonNegative", "\"Amount\" >= 0"));
    }
}
