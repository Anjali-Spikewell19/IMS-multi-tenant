using Microsoft.EntityFrameworkCore;
using IMS.Data.Models;
using IMS.Data.Models.Report;

namespace IMS.Data
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<OtpEntry> OtpEntries => Set<OtpEntry>();
        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<SupplierOrderResult> SupplierOrderResults => Set<SupplierOrderResult>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
