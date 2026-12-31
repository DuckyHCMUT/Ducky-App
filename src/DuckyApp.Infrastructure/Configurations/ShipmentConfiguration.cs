using DuckyApp.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DuckyApp.Infrastructure.Configurations;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.Property(x => x.DeliveryMethod).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.ProxyService).HasMaxLength(50);
        builder.Property(x => x.Notes).HasMaxLength(500);

        builder.HasMany(x => x.Orders)
            .WithOne() // Shipmentプロパティがないので空
            .HasForeignKey(x => x.ShipmentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
