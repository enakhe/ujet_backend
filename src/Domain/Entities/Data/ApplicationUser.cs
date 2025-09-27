using Microsoft.AspNetCore.Identity;
using Ujet.Domain.Entities.Administrator;
using Ujet.Domain.Entities.Configuration;
using Ujet.Domain.Enums;

namespace Ujet.Domain.Entities.Data;
public class ApplicationUser : IdentityUser<Guid>
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? MiddleName { get; set; }
    public string? FullName { get; set; }
    public byte[]? ProfilePicture { get; set; }
    public GenderData Gender { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime LastUpdatedAt { get; set; } = DateTime.Now;

    public Guid BranchId { get; set; }
    public Branch? Branch { get; set; }

    public ICollection<AuditLog>? AuditLogs { get; set; }
}
