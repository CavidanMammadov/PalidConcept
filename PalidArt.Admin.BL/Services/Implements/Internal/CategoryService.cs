using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.DTOs.Category;
using PalidArt.Admin.BL.DTOs.Product;
using PalidArt.Admin.BL.Exceptions.Common;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.BL.Services.Implements.Internal;

public class CategoryService : ICategoryService
{
    private static readonly string[] TargetLangs = { "az", "en", "ru" };

    private readonly IFileService _file;
    private readonly PalidArtDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ITranslationService _translationService;

    public CategoryService(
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

    #region Translation helper

    private async Task ApplyTranslationsAsync(Category category, string name)
    {
        var nameTranslations = await _translationService.TranslateTextAsync(name, "az");

        category.Translations ??= new List<CategoryTranslation>();

        foreach (var lang in TargetLangs)
        {
            string translatedName = nameTranslations.GetValueOrDefault(lang, name);

            var existing = category.Translations
                .FirstOrDefault(t => t.LanguageCode.Equals(lang, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                existing.Name = translatedName;
            }
            else
            {
                category.Translations.Add(new CategoryTranslation
                {
                    CategoryId = category.Id,
                    LanguageCode = lang,
                    Name = translatedName
                });
            }
        }
    }

    #endregion

    public async Task<Category> CreateAsync(CategoryCreateDto dto, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new Exception("Ad boş ola bilməz");

        var existing = await _context.Categories
            .AnyAsync(x => x.Name == dto.Name && !x.IsDeleted);
        if (existing)
            throw new Exception("Bu adda kateqoriya artıq mövcuddur");

        string? imageUrl = null;
        if (dto.Image != null)
        {
            imageUrl = await _file.SaveImageAsync(dto.Image, "Categories");
        }

        Category category = new Category
        {
            Name = dto.Name,
            ImageUrl = imageUrl,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            Translations = new List<CategoryTranslation>()
        };

        await ApplyTranslationsAsync(category, dto.Name);

        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<List<CategoryGetAllDto>> GetAll()
    {
        return await _context.Categories.Where(x => x.IsDeleted == false).Select(x => new CategoryGetAllDto
        {
            Id = x.Id,
            Name = x.Name,
            ImageUrl = x.ImageUrl,
            IsActive = x.IsActive

        }).ToListAsync();
    }

    public async Task<CategoryGetByIdDto?> GetById(Guid id)
    {
        return await _context.Categories.Where(x => x.Id == id && !x.IsDeleted).Select(x => new CategoryGetByIdDto
        {
            Id = x.Id,
            Name = x.Name,
            ImageUrl = x.ImageUrl,
            IsActive = x.IsActive,
            CreatedAt = x.CreatedAt,
            Products = _context.Products.Where(p => p.CategoryId == id && !p.IsDeleted).Select(p => new ProductCategoryDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DiscountedPrice = p.DiscountedPrice,
                DisplayPrice = p.DiscountedPrice ?? p.Price,
                ImageUrl = p.ImageUrl

            }).ToList()
        }).FirstOrDefaultAsync();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.Categories
            .Include(c => c.Translations)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Katagorya tapılmadı.");

        _context.Categories.Remove(data);
        await _context.SaveChangesAsync();
    }

    public async Task<Category> UpdateAsync(Guid id, CategoryUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.Categories
            .Include(c => c.Translations)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Katagorya tapılmadı.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new Exception("Ad bosh ola bilmez");

        string? oldImageUrl = data.ImageUrl;
        string? newImageUrl = null;
        if (dto.Image != null)
        {
            newImageUrl = await _file.SaveImageAsync(dto.Image, "Categories");
            data.ImageUrl = newImageUrl;
        }

        data.Name = dto.Name;
        data.LastModifiedAt = DateTime.UtcNow;

        await ApplyTranslationsAsync(data, dto.Name);

        await _context.SaveChangesAsync();

        if (newImageUrl != null && !string.IsNullOrEmpty(oldImageUrl))
        {
            await _file.DeleteImageAsync(oldImageUrl);
        }

        return data;
    }

    public async Task<List<CategoryGetAllDto>> GetFilteredCategories()
    {
        var excludedIds = new List<string>
        {
            "66d3ca80-3c08-4ab3-f402-08df1b3822af",
            "46c16682-ef6d-47e1-f407-08df1b3822af",
            "bb33e7ca-cef4-4b07-f406-08df1b3822af"
        };

        return await _context.Categories
            .Where(x => !x.IsDeleted && !excludedIds.Contains(x.Id.ToString()))
            .Select(x => new CategoryGetAllDto
            {
                Id = x.Id,
                Name = x.Name,
                ImageUrl = x.ImageUrl,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }
    public async Task<bool> ToggleVisibilityAsync(Guid id)
    {
        var currentUserId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Kateqoriya tapılmadı.");

        data.IsActive = !data.IsActive;
        await _context.SaveChangesAsync();

        return data.IsActive;
    }
}
