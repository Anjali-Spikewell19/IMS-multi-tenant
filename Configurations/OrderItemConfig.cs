using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IMS.Data.Models;

namespace IMS.Configurations
{
    public sealed class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(orderItem => orderItem.OrderItemId);
            builder.Property(orderItem => orderItem.UnitPrice).HasPrecision(18, 2);
            builder.Property(orderItem => orderItem.TotalPrice).HasPrecision(18, 2);

            builder.HasOne(orderItem => orderItem.Order)
                .WithMany(order => order.OrderItems)
                .HasForeignKey(orderItem => orderItem.OrderId)
                .OnDelete(DeleteBehavior.Cascade); //deleting order will delete all it's associated order items

            builder.HasOne(orderItem => orderItem.Product)
                .WithMany(product => product.OrderItems)
                .HasForeignKey(orderItem => orderItem.ProductId)
                .OnDelete(DeleteBehavior.Restrict);//can't delete a product associated with any order item
        }
    }
}
