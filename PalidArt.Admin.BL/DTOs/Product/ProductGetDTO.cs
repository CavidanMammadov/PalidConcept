
namespace PalidArt.Admin.BL.DTOs.Product;

public class ProductGetDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public decimal DisplayPrice { get; set; }
    public string? ImageUrl { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<ProductImageGetDTO> Images { get; set; } = new();
}

public class ProductImageGetDTO
{
    public Guid Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
