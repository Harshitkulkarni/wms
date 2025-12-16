using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Models;
namespace WarehouseManagementSystem.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Item> Items { get; set; }
        public DbSet<Location> Locations { get; set; }

        public DbSet<InboundPurchaseOrder> InboundPurchaseOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // item configuration
            modelBuilder.Entity<Item>(entity =>
            {
                entity.HasIndex(e => e.ItemCode).IsUnique();
                entity.Property(e => e.Weight).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Volume).HasColumnType("decimal(18,2)");
            });

            // Location Configuration
            modelBuilder.Entity<Location>(entity =>
            {
                entity.HasIndex(e => e.LocationCode).IsUnique();
                entity.Property(e => e.Capacity).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<InboundPurchaseOrder>(entity =>
            {
                entity.HasIndex(e => e.ReceiptNumber).IsUnique();
                entity.HasOne(e => e.Item)
                    .WithMany(i => i.InboundPurchaseOrders)
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.StagingLocation)
                    .WithMany()
                    .HasForeignKey(e => e.StagingLocationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

    }
}
