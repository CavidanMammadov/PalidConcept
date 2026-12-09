using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;
public class Testimonial : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; } = 5;
}