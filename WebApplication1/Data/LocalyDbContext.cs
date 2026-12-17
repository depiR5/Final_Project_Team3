using Localy.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace Localy.Mvc.Data;

public class LocalyDbContext : DbContext
{
    public LocalyDbContext(DbContextOptions<LocalyDbContext> options) : base(options) { }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<StoreSettings> StoreSettings => Set<StoreSettings>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistory => Set<OrderStatusHistory>();
    public DbSet<Discount> Discounts => Set<Discount>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>()
            .HasIndex(t => t.Slug)
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(c => new { c.TenantId, c.Slug })
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => new { p.TenantId, p.SKU })
            .IsUnique();

        modelBuilder.Entity<Discount>()
            .HasIndex(d => new { d.TenantId, d.Code })
            .IsUnique();

        modelBuilder.Entity<Customer>()
            .HasIndex(c => new { c.TenantId, c.Phone })
            .IsUnique();

        modelBuilder.Entity<TenantMembership>()
            .HasIndex(m => new { m.TenantId, m.UserId })
            .IsUnique();

        modelBuilder.Entity<OrderItem>()
            .HasOne<Order>()
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId);

        modelBuilder.Entity<OrderStatusHistory>()
            .HasOne<Order>()
            .WithMany(o => o.History)
            .HasForeignKey(h => h.OrderId);
    }
}