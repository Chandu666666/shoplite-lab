using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Models;

namespace ShopLite.Web.Data;

public class ShopLiteDbContext(DbContextOptions<ShopLiteDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().ToTable("Orders");
        modelBuilder.Entity<OrderLine>().ToTable("OrderLines");
        modelBuilder.Entity<Product>().ToTable("Products");
        modelBuilder.Entity<OrderLine>().HasOne(x => x.Order).WithMany(x => x.Lines).HasForeignKey(x => x.OrderId);
    }
}
