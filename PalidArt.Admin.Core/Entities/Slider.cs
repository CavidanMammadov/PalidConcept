using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;

public class Slider :AuditableEntity
{
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}
