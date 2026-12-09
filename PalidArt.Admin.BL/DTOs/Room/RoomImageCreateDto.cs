using Microsoft.AspNetCore.Http;

namespace PalidArt.Admin.BL.DTOs.Room;

public class RoomImageCreateDto
{
    public IFormFile Image { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
}
