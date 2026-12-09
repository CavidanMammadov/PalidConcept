using PalidArt.Admin.BL.DTOs.Slider;
using PalidArt.Admin.Core.Entities;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal;

public interface ISliderService
{
    Task<Slider> CreateAsync (SliderCreateDto dto);
    Task<Slider> UpdateAsync(Guid id, SliderUpdateDto dto);
    Task DeleteAsync (Guid id);
    Task<bool> ToggleVisibilityAsync(Guid id);
    Task<List<SliderGetAllDto>> GetAll(bool isDeleted = false, bool isActive = true);
    Task<SliderGetByIdDto?> GetById(Guid id);
}
