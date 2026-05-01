using CarrierLogisticsHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarrierLogisticsHub.Infrastructure.Data;

/// <summary>
/// Main database context for the application
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Carrier> Carriers => Set<Carrier>();
    public DbSet<ShipmentQuote> ShipmentQuotes => Set<ShipmentQuote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        modelBuilder.Entity<Carrier>().HasQueryFilter(c => !c.IsDeleted);
        modelBuilder.Entity<ShipmentQuote>().HasQueryFilter(q => !q.IsDeleted);
    }
}
