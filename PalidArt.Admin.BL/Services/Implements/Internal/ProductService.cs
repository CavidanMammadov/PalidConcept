using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.Common.Wrappers;
using PalidArt.Admin.BL.DTOs.Product;
using PalidArt.Admin.BL.Exceptions.Common;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.BL.Services.Implements.Internal;

public class ProductService : IProductService
{
    private const int MaxPageSize = 100;

    private readonly PalidArtDbContext _context;
    private readonly IFileService _file;
    private readonly ICurrentUserService _currentUserService;
    private readonly ITranslationService _translationService;

    public ProductService(
        PalidArtDbContext context,
        IFileService file,
        ICurrentUserService currentUserService,
        ITranslationService translationService)
    {
        _context = context;
        _file = file;
        _currentUserService = currentUserService;
        _translationService = translationService;
    }
    private static string CleanLang(string? langCode)
            => string.IsNullOrWhiteSpace(langCode) ? "az" : langCode.Split('-')[0].ToLower().Trim();
    public async Task<Product> CreateAsync(ProductPostDTO dto)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        bool isCategoryExist = await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId);
        if (!isCategoryExist) throw new NotFoundException("Katagorya tapılmadı.");

        string? coverImage = null;
        if (dto.ImageUrl != null)
        {
            coverImage = await _file.SaveImageAsync(dto.ImageUrl, "Products");
        }

        Product product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            DiscountedPrice = dto.DiscountedPrice,
            ImageUrl = coverImage,
            CategoryId = dto.CategoryId,
            Images = new List<ProductImage>(),
            Translations = new List<ProductTranslation>()

        };

        if (dto.Images != null && dto.Images.Any())
        {
            foreach (var image in dto.Images)
            {
                string imageUrl = await _file.SaveImageAsync(image, "Products");
                product.Images.Add(new ProductImage
                {
                    ImageUrl = imageUrl
                });
            }
        }
        var nameTranslationsTask = _translationService.TranslateTextAsync(dto.Name, "az");
        var descTranslationsTask = _translationService.TranslateTextAsync(dto.Description ?? string.Empty, "az");

        await Task.WhenAll(nameTranslationsTask, descTranslationsTask);

        var nameTranslations = await nameTranslationsTask;
        var descTranslations = await descTranslationsTask;

        var targetLangs = new[] { "az", "en", "ru" };

        foreach (var lang in targetLangs)
        {
            product.Translations.Add(new ProductTranslation
            {
                LanguageCode = lang,
                Name = nameTranslations.GetValueOrDefault(lang, dto.Name),
                Description = descTranslations.GetValueOrDefault(lang, dto.Description ?? string.Empty)
            });
        }

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateAsync(Guid id, ProductPutDTO dto)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.Products
            .Include(p => p.Translations)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (data is null) throw new NotFoundException("Mehsul tapılmadı.");

        string? oldCoverImage = data.ImageUrl;
        string? newCoverImage = null;

        data.Name = dto.Name;
        data.Description = dto.Description;
        data.Price = dto.Price;
        data.DiscountedPrice = dto.DiscountedPrice;
        data.CategoryId = dto.CategoryId;

        if (dto.ImageUrl != null)
        {
            newCoverImage = await _file.SaveImageAsync(dto.ImageUrl, "Products");
            data.ImageUrl = newCoverImage;
        }

        if (dto.Images != null && dto.Images.Any())
        {
            data.Images ??= new List<ProductImage>();
            foreach (var image in dto.Images)
            {
                string otherImage = await _file.SaveImageAsync(image, "Products");
                data.Images.Add(new ProductImage
                {
                    ProductId = data.Id,
                    ImageUrl = otherImage
                });
            }
        }

        // --- Avtomatik Tərcümələrin Yenilənməsi ---
        var nameTranslationsTask = _translationService.TranslateTextAsync(dto.Name, "az");
        var descTranslationsTask = _translationService.TranslateTextAsync(dto.Description ?? string.Empty, "az");

        await Task.WhenAll(nameTranslationsTask, descTranslationsTask);

        var nameTranslations = await nameTranslationsTask;
        var descTranslations = await descTranslationsTask;

        var targetLangs = new[] { "az", "en", "ru" };
        data.Translations ??= new List<ProductTranslation>();

        foreach (var lang in targetLangs)
        {
            var existingTranslation = data.Translations
                .FirstOrDefault(t => t.LanguageCode.Equals(lang, StringComparison.OrdinalIgnoreCase));

            string translatedName = nameTranslations.GetValueOrDefault(lang, dto.Name);
            string translatedDesc = descTranslations.GetValueOrDefault(lang, dto.Description ?? string.Empty);

            if (existingTranslation != null)
            {
                existingTranslation.Name = translatedName;
                existingTranslation.Description = translatedDesc;
            }
            else
            {
                data.Translations.Add(new ProductTranslation
                {
                    ProductId = data.Id,
                    LanguageCode = lang,
                    Name = translatedName,
                    Description = translatedDesc
                });
            }
        }

        await _context.SaveChangesAsync();

        if (newCoverImage != null && oldCoverImage != null)
        {
            await _file.DeleteImageAsync(oldCoverImage);
        }

        return data;
    }

    public async Task DeleteAsync(Guid id)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var product = await _context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (product == null) throw new NotFoundException("Mehsul tapılmadı.");

        // Şəkillərin URL-lərini əvvəlcədən yığırıq, fayllar yalnız DB silinməsi uğurlu olandan sonra silinir
        // (sifarişi/səbəti olan məhsul FK səbəbindən silinməyə bilər; belə halda Hide istifadə edin).
        var imageUrls = new List<string>();

        if (!string.IsNullOrEmpty(product.ImageUrl))
            imageUrls.Add(product.ImageUrl);

        if (product.Images != null)
        {
            imageUrls.AddRange(product.Images
                .Where(i => !string.IsNullOrEmpty(i.ImageUrl))
                .Select(i => i.ImageUrl!));
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        foreach (var url in imageUrls)
        {
            await _file.DeleteImageAsync(url);
        }
    }

    public async Task DeleteImageAsync(Guid id)
    {
        var currentUserId = _currentUserService.UserId
          ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.ProductImages.FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Image tapilmadi");
        data.IsDeleted = true;
        await _context.SaveChangesAsync();
    }

    public async Task<List<ProductGetAllDto>> GetAllProductsAsync(bool isDeleted)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(x => x.IsDeleted == isDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(p => new ProductGetAllDto
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = p.Category.Name,
                Price = p.Price,
                DiscountedPrice = p.DiscountedPrice,
                DisplayPrice = p.DiscountedPrice ?? p.Price,
                ImageUrl = p.ImageUrl
            }).ToListAsync();
    }

    public Task<ProductGetDTO?> GetProductByIdAsync(Guid id)
    {
        return _context.Products
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ProductGetDTO
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                DiscountedPrice = x.DiscountedPrice,
                DisplayPrice = x.DiscountedPrice ?? x.Price,
                ImageUrl = x.ImageUrl,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,
                Images = x.Images!
                    .Where(i => !i.IsDeleted)
                    .Select(i => new ProductImageGetDTO { Id = i.Id, ImageUrl = i.ImageUrl })
                    .ToList()
            }).FirstOrDefaultAsync();
    }

    public async Task<List<ProductGetAllDto>> GetWithPagination(int take, int page, bool isDeleted, bool? isActive = null)
    {
        page = Math.Max(page, 1);
        take = Math.Clamp(take, 1, MaxPageSize);

        var query = _context.Products
            .AsNoTracking()
            .Where(x => x.IsDeleted == isDeleted);

        // Əgər isActive dəyəri göndərilibsə, filtrə əlavə edirik
        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * take)
            .Take(take)
            .Select(x => new ProductGetAllDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                DiscountedPrice = x.DiscountedPrice,
                DisplayPrice = x.DiscountedPrice ?? x.Price,
                ImageUrl = x.ImageUrl
            }).ToListAsync();
    }

    public async Task<Response<List<ProductGetAllDto>>> GetAllCatagoryProductsAsync(
    ProductFilterDTO filter,
    string langCode = "az",
    CancellationToken cancellationToken = default)
    {
        var cleanLang = CleanLang(langCode);

        IQueryable<Product> query = _context.Products
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        // Category
        if (filter?.CategoryId.HasValue == true && filter.CategoryId.Value != Guid.Empty)
        {
            query = query.Where(x => x.CategoryId == filter.CategoryId.Value);
        }

        // IsActive filteri (true, false və ya null gələ bilər)
        if (filter?.IsActive.HasValue == true)
        {
            var isActive = filter.IsActive.Value;
            query = query.Where(x => x.IsActive == isActive);
        }
        // Min qiymət filtri
        if (filter?.MinPrice.HasValue == true)
        {
            var min = filter.MinPrice.Value;
            query = query.Where(p => (p.DiscountedPrice ?? p.Price) >= min);
        }

        // Max qiymət
        if (filter?.MaxPrice.HasValue == true)
        {
            var max = filter.MaxPrice.Value;
            query = query.Where(p => (p.DiscountedPrice ?? p.Price) <= max);
        }

        // Ada görə axtarış (əsas ad + bütün tərcümələr)
        if (!string.IsNullOrWhiteSpace(filter?.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(p =>
                (p.Name != null && p.Name.ToLower().Contains(search)) ||
                p.Translations.Any(t => t.Name.ToLower().Contains(search)));
        }

        var sortBy = filter?.SortBy ?? ProductSortType.Default;

        if (sortBy == ProductSortType.Default)
        {
            query = query.OrderByDescending(x => x.CreatedAt);
        }

        var projected = query.Select(p => new ProductGetAllDto
        {
            Id = p.Id,
            CategoryId = p.CategoryId,
            CategoryName = p.Category != null ? p.Category.Name : null,
            Name = p.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(cleanLang)).Select(t => t.Name).FirstOrDefault()
                   ?? p.Translations.Select(t => t.Name).FirstOrDefault()
                   ?? p.Name
                   ?? string.Empty,
            Price = p.Price,
            DiscountedPrice = p.DiscountedPrice,
            DisplayPrice = p.DiscountedPrice ?? p.Price,
            ImageUrl = p.ImageUrl
        });

        // A-Z / Z-A seçilmiş dilə uyğun ada görə
        projected = sortBy switch
        {
            ProductSortType.NameAsc => projected.OrderBy(x => x.Name),
            ProductSortType.NameDesc => projected.OrderByDescending(x => x.Name),
            _ => projected
        };

        var products = await projected.ToListAsync(cancellationToken);

        return Response<List<ProductGetAllDto>>.GetSuccessResponse(products, "Məhsullar uğurla gətirildi.");
    }
    public async Task<bool> ToggleVisibilityAsync(Guid id)
    {
        var currentUserId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Məhsul tapılmadı.");

        data.IsActive = !data.IsActive;
        await _context.SaveChangesAsync();

        return data.IsActive;
    }
}
