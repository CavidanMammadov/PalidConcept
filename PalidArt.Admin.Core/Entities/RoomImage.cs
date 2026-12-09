using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;

public class RoomImage : AuditableEntity
{
    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string ImageUrl { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
}
