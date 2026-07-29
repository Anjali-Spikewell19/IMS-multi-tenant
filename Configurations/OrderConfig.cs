using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IMS.Data.Models;

namespace IMS.Configurations
{
    public sealed class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(order => order.OrderId);
            builder.Property(order => order.OrderDate).IsRequired();
            builder.Property(order => order.TotAmount).HasPrecision(18, 2);

            builder.HasOne(order => order.User)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict); //User with any order can't be deleted

            builder.HasOne(order => order.Tenant)
                .WithMany(tenant => tenant.Orders)
                .HasForeignKey(order => order.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
