using Microsoft.AspNetCore.Http;

namespace PalidArt.Admin.BL.DTOs.Room;

public class RoomUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IFormFile? Image { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
}
