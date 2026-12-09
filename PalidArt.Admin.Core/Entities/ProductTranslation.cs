using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;
public class ProductTranslation : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string LanguageCode { get; set; } = "az"; // az, en, ru
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
