using Microsoft.AspNetCore.Identity;
using Ujet.Domain.Entities.Administrator;

namespace Ujet.Domain.Entities.Data;
public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    public ICollection<RolePermission>? RolePermissions { get; set; }
}
