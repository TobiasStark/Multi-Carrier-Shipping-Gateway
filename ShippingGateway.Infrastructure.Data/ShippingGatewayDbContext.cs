using Microsoft.EntityFrameworkCore;
using ShippingGateway.Infrastructure.Data.Entities;

namespace ShippingGateway.Infrastructure.Data;

public class ShippingGatewayDbContext : DbContext
{
    public ShippingGatewayDbContext(DbContextOptions<ShippingGatewayDbContext> options)
        : base(options)
    {
    }

    public DbSet<ShipmentEntity> Shipments { get; set; }
    public DbSet<ShipmentHistoryEntity> ShipmentHistory { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ShipmentEntity>(entity =>
        {
            entity.HasIndex(e => e.TrackingNumber).IsUnique();
            entity.Property(e => e.WeightKg).HasPrecision(10, 2);
            entity.Property(e => e.LengthCm).HasPrecision(10, 2);
            entity.Property(e => e.WidthCm).HasPrecision(10, 2);
            entity.Property(e => e.HeightCm).HasPrecision(10, 2);
        });

        modelBuilder.Entity<ShipmentHistoryEntity>(entity =>
        {
            entity.HasOne(e => e.Shipment)
                .WithMany(s => s.History)
                .HasForeignKey(e => e.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}