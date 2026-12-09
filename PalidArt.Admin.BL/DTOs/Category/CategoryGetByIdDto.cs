using PalidArt.Admin.BL.DTOs.Product;

namespace PalidArt.Admin.BL.DTOs.Category;

public class CategoryGetByIdDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ImageUrl { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<ProductCategoryDto> Products { get; set; } = new List<ProductCategoryDto>();
}
