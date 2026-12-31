using DuckyApp.Domain;
using Microsoft.EntityFrameworkCore;

namespace DuckyApp.Infrastructure;

public class DuckyDbContext(DbContextOptions<DuckyDbContext> options) : DbContext(options)
{
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DuckyDbContext).Assembly);
    }
}