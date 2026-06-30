using Microsoft.EntityFrameworkCore;
using Parts.Domain;
using Inventory.Domain;
using Suppliers.Domain;
using Procurement.Domain;
using Forklifts.Domain;

namespace WMS.Infrastructure;

/// <summary>
/// Jedinstveni EF Core DbContext koji "podrzava" perzistenciju za sve module
/// (modularni monolit - jedna baza, jasno odvojene tabele po modulu preko sema/imenovanja).
/// </summary>
public class WmsDbContext : DbContext
{
    public WmsDbContext(DbContextOptions<WmsDbContext> options) : base(options) { }

    public DbSet<Part> Parts => Set<Part>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<SupplierPartPrice> SupplierPartPrices => Set<SupplierPartPrice>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<Forklift> Forklifts => Set<Forklift>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Part>(b =>
        {
            b.ToTable("Parts");
            b.HasKey(p => p.Id);
            b.HasIndex(p => p.Code).IsUnique();
            b.Property(p => p.Code).IsRequired().HasMaxLength(50);
            b.Property(p => p.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<StockItem>(b =>
        {
            b.ToTable("StockItems");
            b.HasKey(s => s.Id);
            b.Property(s => s.PartId).IsRequired();
            b.Property(s => s.Location).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<StockTransaction>(b =>
        {
            b.ToTable("StockTransactions");
            b.HasKey(t => t.Id);
        });

        modelBuilder.Entity<Supplier>(b =>
        {
            b.ToTable("Suppliers");
            b.HasKey(s => s.Id);
            b.Property(s => s.Name).IsRequired().HasMaxLength(200);
            b.Metadata.FindNavigation(nameof(Supplier.PartPrices))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
            b.OwnsMany(s => s.PartPrices, pp =>
            {
                pp.ToTable("SupplierPartPrices");
                pp.WithOwner().HasForeignKey("SupplierId");
                pp.Property<Guid>("Id");
                pp.HasKey("Id");
            });
        });

        modelBuilder.Entity<PurchaseOrder>(b =>
        {
            b.ToTable("PurchaseOrders");
            b.HasKey(p => p.Id);
            b.Metadata.FindNavigation(nameof(PurchaseOrder.Lines))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
            b.OwnsMany(p => p.Lines, l =>
            {
                l.ToTable("PurchaseOrderLines");
                l.WithOwner().HasForeignKey("PurchaseOrderId");
                l.Property<Guid>("Id");
                l.HasKey("Id");
            });
        });

        modelBuilder.Entity<Forklift>(b =>
        {
            b.ToTable("Forklifts");
            b.HasKey(f => f.Id);
            b.Property(f => f.Model).IsRequired().HasMaxLength(100);
            b.Property(f => f.SerialNumber).IsRequired().HasMaxLength(100);
            b.Metadata.FindNavigation(nameof(Forklift.ServiceHistory))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
            b.OwnsMany(f => f.ServiceHistory, sh =>
            {
                sh.ToTable("ForkliftServiceRecords");
                sh.WithOwner().HasForeignKey("ForkliftId");
                sh.Property<Guid>("Id");
                sh.HasKey("Id");
            });
        });
    }
}
