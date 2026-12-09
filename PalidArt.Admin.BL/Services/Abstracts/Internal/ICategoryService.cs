using PalidArt.Admin.BL.DTOs.Category;
using PalidArt.Admin.Core.Entities;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal;

public interface ICategoryService
{
    Task<Category> CreateAsync(CategoryCreateDto dto, CancellationToken cancellationToken = default);
    Task<Category> UpdateAsync(Guid id, CategoryUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> ToggleVisibilityAsync(Guid id);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<CategoryGetAllDto>> GetAll();
    Task<CategoryGetByIdDto?> GetById(Guid id);
    Task<List<CategoryGetAllDto>> GetFilteredCategories();
}
