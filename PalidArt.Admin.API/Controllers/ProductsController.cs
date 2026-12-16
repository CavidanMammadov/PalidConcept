using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.DTOs.Product;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.BL.Services.Implements.Internal;

namespace PalidArt.Admin.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController(IProductService _service) : ControllerBase
{
    private string CurrentLangCode =>
            Request.Headers["Accept-Language"].ToString().Split(',').FirstOrDefault()?.Trim() is { Length: > 0 } lang
                ? lang
                : "az";
    [HttpGet]
    public async Task<IActionResult> GetAll(bool isDeleted)
    {
        var datas = await _service.GetAllProductsAsync(isDeleted);
        return Ok(datas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var data = await _service.GetProductByIdAsync(id);
        return Ok(data);
    }

    [HttpGet("GetWithPagination")]
    public async Task<IActionResult> GetWithPagination(int take, int page, bool isDeleted, [FromQuery] bool? isActive = null)
    {
        var datas = await _service.GetWithPagination(take, page,isDeleted, isActive);
        return Ok(datas);
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromForm] ProductPostDTO dto)
    {
        var product = await _service.CreateAsync(dto);
        return Ok(product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromForm] ProductPutDTO dto)
    {
        var data = await _service.UpdateAsync(id, dto);
        return Ok(data);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return Ok("Removed");
    }
    [HttpDelete("DeleteImage")]
    public async    Task<IActionResult> DeleteImage(Guid id)
    {
        await _service.DeleteImageAsync(id);
        return Ok("Deleted");
    }

    [HttpPatch("{id}/toggle-visibility")]
    public async Task<IActionResult> ToggleVisibility(Guid id)
    {
        var isActive = await _service.ToggleVisibilityAsync(id);
        return Ok(new { id, isActive });
    }

    [HttpGet("category-products")]
    public async Task<IActionResult> GetAllCategoryProducts(
    [FromQuery] Guid? categoryId,
    [FromQuery] decimal? minPrice,
    [FromQuery] decimal? maxPrice,
    [FromQuery] string? search,
    [FromQuery] bool? isActive,
    [FromQuery] ProductSortType sortBy = ProductSortType.Default,
    [FromQuery] string? lang = null,
    CancellationToken cancellationToken = default)
    {
        var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;

        var filter = new ProductFilterDTO
        {
            CategoryId = categoryId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Search = search,
            IsActive = isActive,
            SortBy = sortBy
        };

        var result = await _service.GetAllCatagoryProductsAsync(filter, selectedLang, cancellationToken);
        return Ok(result);
    }

}
    /*    [HttpPost]
        public async Task<IActionResult> Create([FromForm] ProductPostDTO dto)
        {
            var product = await _service.CreateAsync(dto);
            var result = await _service.GetProductByIdAsync(product.Id);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromForm] ProductPutDTO dto)
        {
            await _service.UpdateAsync(id, dto);
            var result = await _service.GetProductByIdAsync(id);
            return Ok(result);
        }*/
