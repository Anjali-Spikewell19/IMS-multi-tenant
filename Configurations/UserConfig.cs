using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IMS.Data.Models;

namespace IMS.Configurations
{
    public sealed class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(user => user.UserId);
            builder.Property(user => user.FirstName).HasMaxLength(50).IsRequired();
            builder.Property(user => user.LastName).HasMaxLength(50).IsRequired();
            builder.Property(user => user.Gender).HasMaxLength(20).IsRequired();
            builder.Property(user => user.Address).HasMaxLength(250).IsRequired();
            builder.Property(user => user.Phone).HasMaxLength(20).IsRequired();
            builder.Property(user => user.Email).HasMaxLength(200).IsRequired();
            builder.Property(user => user.RoleId).IsRequired();

            builder.HasOne(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(user => user.Tenant)
                .WithMany(tenant => tenant.Users)
                .HasForeignKey(user => user.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(user => user.Password).HasMaxLength(500).IsRequired();
            builder.Property(user => user.CreatedAt).IsRequired();
            builder.HasIndex(user => user.Email).IsUnique(); //unique index for email(every user should have unique email)
            builder.HasIndex(user => user.Phone).IsUnique();

        }
    }
}
