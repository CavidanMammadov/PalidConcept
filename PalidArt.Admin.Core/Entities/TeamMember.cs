using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;

public class TeamMember : AuditableEntity
{
    public string FullName { get; set; } = null!;
    public string Position { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}
