using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IMS.Data.Models;

namespace IMS.Configurations
{
    public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(role => role.RoleId);
            builder.Property(role => role.Name).HasMaxLength(100).IsRequired();
            builder.HasIndex(role => role.Name).IsUnique();
        }
    }
}
