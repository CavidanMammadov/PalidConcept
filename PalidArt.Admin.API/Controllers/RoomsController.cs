using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.DTOs.Room;
using PalidArt.Admin.BL.Services.Abstracts.Internal;

namespace PalidArt.Admin.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoomsController(IRoomService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool isDeleted = false,
        [FromQuery] bool? isActive = null)
    {
        return Ok(await service.GetAllAsync(isDeleted, isActive));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var room = await service.GetByIdAsync(id);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] RoomCreateDto dto)
    {
        return Ok(await service.CreateAsync(dto));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromForm] RoomUpdateDto dto)
    {
        return Ok(await service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await service.DeleteAsync(id);
        return Ok("Deleted");
    }

    [HttpPatch("{id:guid}/toggle-visibility")]
    public async Task<IActionResult> ToggleVisibility(Guid id)
    {
        var isActive = await service.ToggleVisibilityAsync(id);
        return Ok(new { id, isActive });
    }

    [HttpPost("{roomId:guid}/images")]
    public async Task<IActionResult> AddImage(Guid roomId, [FromForm] RoomImageCreateDto dto)
    {
        return Ok(await service.AddImageAsync(roomId, dto));
    }

    [HttpPut("images/{imageId:guid}")]
    public async Task<IActionResult> UpdateImage(Guid imageId, RoomImageUpdateDto dto)
    {
        return Ok(await service.UpdateImageAsync(imageId, dto));
    }

    [HttpDelete("images/{imageId:guid}")]
    public async Task<IActionResult> DeleteImage(Guid imageId)
    {
        await service.DeleteImageAsync(imageId);
        return Ok("Deleted");
    }

    [HttpPost("{roomId:guid}/hotspots")]
    public async Task<IActionResult> AddHotspot(Guid roomId, RoomHotspotCreateDto dto)
    {
        return Ok(await service.AddHotspotAsync(roomId, dto));
    }

    [HttpPut("hotspots/{hotspotId:guid}")]
    public async Task<IActionResult> UpdateHotspot(Guid hotspotId, RoomHotspotUpdateDto dto)
    {
        return Ok(await service.UpdateHotspotAsync(hotspotId, dto));
    }

    [HttpDelete("hotspots/{hotspotId:guid}")]
    public async Task<IActionResult> DeleteHotspot(Guid hotspotId)
    {
        await service.DeleteHotspotAsync(hotspotId);
        return Ok("Deleted");
    }
}
