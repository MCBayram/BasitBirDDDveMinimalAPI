using EfCoreExample.Domain.Shipments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EfCoreExample.Infrastructure.EntityFrameworkCore.TypeConfigurations;

internal sealed class ShipmentTypeConfiguration: IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("shipments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.Status)
            .HasColumnName("status");
        
        builder.Property(x => x.No)
            .HasMaxLength(6)
            .HasColumnName("no");
        
        builder.Property(x => x.Eta)
            .HasColumnName("eta");
        
        builder.Property(x => x.Ata)
            .HasDefaultValueSql("now()")
            .HasColumnName("ata");
    }
}