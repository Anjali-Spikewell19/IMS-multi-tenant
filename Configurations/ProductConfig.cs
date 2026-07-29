using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IMS.Data.Models;

namespace IMS.Configurations
{
    public sealed class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(product => product.ProductId);
            builder.Property(product => product.ProductName).HasMaxLength(100).IsRequired();
            builder.Property(product => product.Description).HasMaxLength(250).IsRequired();
            builder.Property(product => product.Price).HasPrecision(18, 2).IsRequired();
            builder.Property(product => product.QuantityInStock).IsRequired();
            builder.Property(product => product.CreatedAt).IsRequired();

            builder.HasOne(product => product.Supplier)
                .WithMany(supplier => supplier.Products)
                .HasForeignKey(product => product.SupplierId)
                .OnDelete(DeleteBehavior.Restrict); //Supplier with any product can't be deleted

            builder.HasOne(product => product.Tenant)
                .WithMany(tenant => tenant.Products)
                .HasForeignKey(product => product.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(product => product.ProductName).IsUnique();
        }
    }
}
