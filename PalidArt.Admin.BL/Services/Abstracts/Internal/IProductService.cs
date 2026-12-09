using PalidArt.Admin.BL.Common.Wrappers;
using PalidArt.Admin.BL.DTOs.Product;
using PalidArt.Admin.Core.Entities;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal;

public interface IProductService
{
    Task<Product> CreateAsync(ProductPostDTO dto);
    Task<Product> UpdateAsync(Guid id, ProductPutDTO dto);
    Task DeleteAsync(Guid id);
    Task<bool> ToggleVisibilityAsync(Guid id);
    Task DeleteImageAsync(Guid id);
    Task<Response<List<ProductGetAllDto>>> GetAllCatagoryProductsAsync(
            ProductFilterDTO filter,
            string langCode = "az",
            CancellationToken cancellationToken = default);

    Task<List<ProductGetAllDto>> GetAllProductsAsync(bool isDeleted);
    Task<ProductGetDTO> GetProductByIdAsync(Guid id);
    Task<List<ProductGetAllDto>> GetWithPagination(int take, int page,bool isDeleted, bool? isActive = null);

}
