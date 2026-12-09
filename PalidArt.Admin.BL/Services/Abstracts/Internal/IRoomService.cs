using PalidArt.Admin.BL.DTOs.Room;
using PalidArt.Admin.Core.Entities;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal;

public interface IRoomService
{
    Task<List<RoomGetAllDto>> GetAllAsync(bool isDeleted = false, bool? isActive = null);
    Task<RoomGetByIdDto?> GetByIdAsync(Guid id);
    Task<Room> CreateAsync(RoomCreateDto dto);
    Task<Room> UpdateAsync(Guid id, RoomUpdateDto dto);
    Task DeleteAsync(Guid id);
    Task<bool> ToggleVisibilityAsync(Guid id);

    Task<RoomImage> AddImageAsync(Guid roomId, RoomImageCreateDto dto);
    Task<RoomImage> UpdateImageAsync(Guid imageId, RoomImageUpdateDto dto);
    Task DeleteImageAsync(Guid imageId);

    Task<RoomHotspot> AddHotspotAsync(Guid roomId, RoomHotspotCreateDto dto);
    Task<RoomHotspot> UpdateHotspotAsync(Guid hotspotId, RoomHotspotUpdateDto dto);
    Task DeleteHotspotAsync(Guid hotspotId);
}
