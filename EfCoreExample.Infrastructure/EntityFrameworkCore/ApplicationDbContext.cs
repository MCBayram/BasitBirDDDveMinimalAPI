using EfCoreExample.Domain.Shipments;
using EfCoreExample.Infrastructure.EntityFrameworkCore.TypeConfigurations;
using Microsoft.EntityFrameworkCore;

namespace EfCoreExample.Infrastructure.EntityFrameworkCore;

public sealed class ApplicationDbContext: DbContext
{
    
    public DbSet<Shipment> Shipments { get; set; }
    
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ShipmentTypeConfiguration());
    }
}