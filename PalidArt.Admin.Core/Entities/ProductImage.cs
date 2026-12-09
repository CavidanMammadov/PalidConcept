using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;

public class ProductImage :AuditableEntity
{
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public string? ImageUrl { get; set; }

}
