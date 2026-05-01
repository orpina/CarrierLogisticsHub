using CarrierLogisticsHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarrierLogisticsHub.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for Carrier entity
/// </summary>
public class CarrierConfiguration : IEntityTypeConfiguration<Carrier>
{
    public void Configure(EntityTypeBuilder<Carrier> builder)
    {
        builder.ToTable("Carriers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.BaseRate)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(c => c.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.DeletedBy)
            .HasMaxLength(100);

        builder.HasIndex(c => c.IsActive);
        builder.HasIndex(c => c.IsDeleted);

        builder.HasMany(c => c.ShipmentQuotes)
            .WithOne(q => q.Carrier)
            .HasForeignKey(q => q.CarrierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
