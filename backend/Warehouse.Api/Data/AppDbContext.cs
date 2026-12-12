using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Models;

namespace Warehouse.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Storage> Storages => Set<Storage>();
    public DbSet<Part> Parts => Set<Part>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Part>().HasIndex(p => p.Sku).IsUnique();
        mb.Entity<Part>().HasIndex(p => p.OemNumber);
        mb.Entity<Part>().HasOne(p => p.Brand).WithMany().HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<Part>().HasOne(p => p.Category).WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);

        // одна запчастина на одному складі = один рядок залишку
        mb.Entity<StockItem>().HasIndex(s => new { s.PartId, s.StorageId }).IsUnique();
        mb.Entity<StockItem>().HasOne(s => s.Part).WithMany(p => p.StockItems).HasForeignKey(s => s.PartId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<StockItem>().HasOne(s => s.Storage).WithMany().HasForeignKey(s => s.StorageId).OnDelete(DeleteBehavior.Restrict);
        // залишок не може бути від'ємним (захист на рівні БД)
        mb.Entity<StockItem>().ToTable(t => t.HasCheckConstraint("CK_StockItem_Quantity", "Quantity >= 0"));

        mb.Entity<StockMovement>().HasOne(m => m.Part).WithMany().HasForeignKey(m => m.PartId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<StockMovement>().HasOne(m => m.Storage).WithMany().HasForeignKey(m => m.StorageId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<StockMovement>().HasOne(m => m.Supplier).WithMany().HasForeignKey(m => m.SupplierId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<StockMovement>().HasOne(m => m.Customer).WithMany().HasForeignKey(m => m.CustomerId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<StockMovement>().HasIndex(m => m.CreatedAt);
    }
}
