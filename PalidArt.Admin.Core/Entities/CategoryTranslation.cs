using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;

public class CategoryTranslation : BaseEntity
{
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public string LanguageCode { get; set; } = "az"; // az, en, ru
    public string Name { get; set; } = string.Empty;
}
