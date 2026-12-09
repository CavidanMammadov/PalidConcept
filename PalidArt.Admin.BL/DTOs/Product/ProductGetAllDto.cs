namespace PalidArt.Admin.BL.DTOs.Product;

public class ProductGetAllDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? CategoryName { get; set; }
    public Guid CategoryId { get; set; }
    public bool IsActive { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public decimal DisplayPrice { get; set; }
    public string? ImageUrl { get; set; }
}
