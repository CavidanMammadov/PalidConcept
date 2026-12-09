using Microsoft.AspNetCore.Http;

namespace PalidArt.Admin.BL.DTOs.Room;

public class RoomCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IFormFile Image { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}
