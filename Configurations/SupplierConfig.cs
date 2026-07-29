using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IMS.Data.Models;

namespace IMS.Configurations
{
    public sealed class SupplierConfig : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasKey(supplier => supplier.SupplierId);
            builder.Property(supplier => supplier.SupplierName).HasMaxLength(100).IsRequired();
            builder.Property(supplier => supplier.ContactPerson).HasMaxLength(100).IsRequired();
            builder.Property(supplier => supplier.Phone).HasMaxLength(20).IsRequired();
            builder.Property(supplier => supplier.Email).HasMaxLength(100).IsRequired();
            builder.Property(supplier => supplier.Address).HasMaxLength(200).IsRequired();
            builder.HasIndex(supplier => supplier.Email).IsUnique();

            builder.HasOne(supplier => supplier.Tenant)
                .WithMany(tenant => tenant.Suppliers)
                .HasForeignKey(supplier => supplier.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
