using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.DTOs.TeamMember;
using PalidArt.Admin.BL.Services.Abstracts.Internal;

namespace PalidArt.Admin.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TeamMembersController(ITeamMemberService _service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isDeleted = false, [FromQuery] bool isActive = true)
        => Ok(await _service.GetAll(isDeleted, isActive));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
        => Ok(await _service.GetById(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] TeamMemberCreateDto dto)
        => Ok(await _service.CreateAsync(dto));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromForm] TeamMemberUpdateDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return Ok("Deleted");
    }

    [HttpPatch("{id:guid}/toggle-visibility")]
    public async Task<IActionResult> ToggleVisibility(Guid id)
    {
        var isActive = await _service.ToggleVisibilityAsync(id);
        return Ok(new { id, isActive });
    }
}
