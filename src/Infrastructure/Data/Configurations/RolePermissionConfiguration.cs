using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ujet.Domain.Entities.Administrator;

namespace Ujet.Infrastructure.Data.Configurations;
public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.HasKey(rp => new { rp.ApplicationRoleId, rp.PermissionId });

        builder.HasOne(rp => rp.ApplicationRole)
               .WithMany(r => r.RolePermissions)
               .HasForeignKey(rp => rp.ApplicationRoleId);

        builder.HasOne(rp => rp.Permission)
               .WithMany(p => p.RolePermissions)
               .HasForeignKey(rp => rp.PermissionId);
    }
}
