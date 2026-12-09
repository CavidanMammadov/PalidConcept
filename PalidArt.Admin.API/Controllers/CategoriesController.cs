using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.DTOs.Category;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.BL.Services.Implements.Internal;

namespace PalidArt.Admin.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController(ICategoryService _service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var datas = await _service.GetAll();
        return Ok(datas);
    }

    [HttpGet("filtered")]
    public async Task<IActionResult> GetFilteredCategories()
    {
        var categories = await _service.GetFilteredCategories();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var data = await _service.GetById(id);
        return Ok(data);
    }
    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateDto dto, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateAsync(dto, cancellationToken);
        return Ok(data);
    }
    [HttpPut]
    public async Task<IActionResult> Update(Guid id, CategoryUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateAsync(id, dto,cancellationToken);
        return Ok(data);
    }
    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return Ok("Hided");

    }

    [HttpPatch("{id}/toggle-visibility")]
    public async Task<IActionResult> ToggleVisibility(Guid id)
    {
        var isActive = await _service.ToggleVisibilityAsync(id);
        return Ok(new { id, isActive });
    }

}