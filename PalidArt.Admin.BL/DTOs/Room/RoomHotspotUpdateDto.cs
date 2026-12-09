namespace PalidArt.Admin.BL.DTOs.Room;

public class RoomHotspotUpdateDto
{
    public Guid ProductId { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal X { get; set; }
    public decimal Y { get; set; }
    public string? Description { get; set; }
}
