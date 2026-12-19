
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_DAL.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Platform
        public DbSet<Plan> Plans => Set<Plan>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<ReservedSlug> ReservedSlugs => Set<ReservedSlug>();

        // Tenancy
        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();
        public DbSet<StoreSetting> StoreSettings => Set<StoreSetting>();
        public DbSet<TenantSubscription> TenantSubscriptions => Set<TenantSubscription>();

        // Catalogue and Inventory
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();

        // Customers and Orders
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Discount> Discounts => Set<Discount>();
        public DbSet<TenantOrderCounter> TenantOrderCounters => Set<TenantOrderCounter>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<OrderStatusHistory> OrderStatusHistory => Set<OrderStatusHistory>();
        public DbSet<DiscountRedemption> DiscountRedemptions => Set<DiscountRedemption>();
        public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();

        // Cart (Storefront)
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();

        // Audit and Notifications
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly
            );

            // SQL Server rejects multiple cascade paths (e.g. Tenants -> Orders -> ... and Tenants -> Customers -> Orders).
            // Localy_DB.sql defines no ON DELETE CASCADE, so use NO ACTION for every foreign key to match it.
            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
            }
        }
    }
}
