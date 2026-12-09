using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;
public class Contact : AuditableEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Message { get; set; } = null!;
}
