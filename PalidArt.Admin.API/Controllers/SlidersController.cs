using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.DTOs.Category;
using PalidArt.Admin.BL.DTOs.Slider;
using PalidArt.Admin.BL.Services.Abstracts.Internal;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PalidArt.Admin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SlidersController(ISliderService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool isDeleted = false, [FromQuery] bool isActive = true)
        {
            var datas = await _service.GetAll(isDeleted, isActive);
            return Ok(datas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var data = await _service.GetById(id);
            return Ok(data);
        }
        [HttpPost]
        public async Task<IActionResult> Create(SliderCreateDto dto)
        {
            var data = await _service.CreateAsync(dto);
            return Ok(data);
        }
        [HttpPut]
        public async Task<IActionResult> Update(Guid id, SliderUpdateDto dto)
        {
            var data = await _service.UpdateAsync(id, dto);
            return Ok(data);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return Ok("Deleted");

        }

        [HttpPatch("{id}/toggle-visibility")]
        public async Task<IActionResult> ToggleVisibility(Guid id)
        {
            var isActive = await _service.ToggleVisibilityAsync(id);
            return Ok(new { id, isActive });
        }

    }
}