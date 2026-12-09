using Microsoft.AspNetCore.Http;

namespace PalidArt.Admin.BL.DTOs.Product;

public class ProductPostDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public IFormFile? ImageUrl { get; set; }
    public Guid CategoryId { get; set; }
    public List<IFormFile>? Images { get; set; }
}
