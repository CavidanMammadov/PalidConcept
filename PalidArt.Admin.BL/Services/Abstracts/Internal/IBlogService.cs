using PalidArt.Admin.BL.DTOs.Blog;
using PalidArt.Admin.BL.DTOs.Product;
using PalidArt.Admin.Core.Entities;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal
{
    public interface IBlogService
    {
        Task<Blog> CreateAsync(BlogCreateDto dto);
        Task<Blog> UpdateAsync(Guid id, BlogUpdateDto dto);
        Task DeleteAsync(Guid id);
        Task<bool> ToggleVisibilityAsync(Guid id);
        Task<BlogGetByIdDto> GetByIdAsync(Guid id);
        Task<List<BlogGetAllDto>> GetAllAsync(bool isDeleted, bool isActive);
        Task<List<BlogGetAllDto>> GetWithPagination(int take, int page, bool isDeleted, bool isActive);
    }
}
