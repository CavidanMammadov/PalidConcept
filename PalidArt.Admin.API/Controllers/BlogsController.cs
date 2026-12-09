using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.DTOs.Blog;
using PalidArt.Admin.BL.Services.Abstracts.Internal;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PalidArt.Admin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController(IBlogService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(bool isDeleted, bool isActive)
        {
            var datas = await _service.GetAllAsync(isDeleted, isActive);
            return Ok(datas);
        }

        [HttpGet("GetWithPagination")]
        public async Task<IActionResult> GetWithPagination(int take, int page, bool isDeleted, bool isActive)
        {
            var datas = await _service.GetWithPagination(take, page, isDeleted, isActive);
            return Ok(datas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var data = await _service.GetByIdAsync(id);
            return Ok(data);
        }



        [HttpPost]
        public async Task<IActionResult> Create(BlogCreateDto dto)
        {
            var data = await _service.CreateAsync(dto);
            return Ok(data);
        }
        [HttpPut]
        public async Task<IActionResult> Update(Guid id, BlogUpdateDto dto)
        {
            var data = await _service.UpdateAsync(id, dto);
            return Ok(data);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return Ok("Hided");

        }

        [HttpPatch("{id}/toggle-visibility")]
        public async Task<IActionResult> ToggleVisibility(Guid id)
        {
            var isActive = await _service.ToggleVisibilityAsync(id);
            return Ok(new { id, isActive });
        }
    }
}
