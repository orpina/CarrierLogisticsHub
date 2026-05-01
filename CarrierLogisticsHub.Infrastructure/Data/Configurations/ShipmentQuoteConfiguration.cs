using CarrierLogisticsHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarrierLogisticsHub.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for ShipmentQuote entity
/// </summary>
public class ShipmentQuoteConfiguration : IEntityTypeConfiguration<ShipmentQuote>
{
    public void Configure(EntityTypeBuilder<ShipmentQuote> builder)
    {
        builder.ToTable("ShipmentQuotes");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.CarrierId)
            .IsRequired();

        builder.Property(q => q.OriginZipCode)
            .IsRequired()
            .HasMaxLength(5);

        builder.Property(q => q.DestinationZipCode)
            .IsRequired()
            .HasMaxLength(5);

        builder.Property(q => q.Weight)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(q => q.TotalCost)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(q => q.IdempotencyKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(q => q.CreatedAt)
            .IsRequired();

        builder.Property(q => q.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(q => q.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(q => q.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(q => q.DeletedBy)
            .HasMaxLength(100);

        builder.HasIndex(q => q.CarrierId);
        builder.HasIndex(q => q.CreatedAt);
        builder.HasIndex(q => q.IsDeleted);
        builder.HasIndex(q => q.IdempotencyKey).IsUnique();
        builder.HasIndex(q => new { q.OriginZipCode, q.DestinationZipCode, q.Weight, q.CarrierId });
    }
}
