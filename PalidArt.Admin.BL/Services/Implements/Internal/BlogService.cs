using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.DTOs.Blog;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;
using PalidArt.Admin.BL.Exceptions.Common;

namespace PalidArt.Admin.BL.Services.Implements.Internal;

public class BlogService : IBlogService
{
    private readonly PalidArtDbContext _context;
    private readonly IFileService _fileService;
    private readonly ICurrentUserService _currentUserService;
    public BlogService(PalidArtDbContext context, IFileService fileService,ICurrentUserService currentUserService)
    {
        _context = context;
        _fileService = fileService;
        _currentUserService = currentUserService;
    }

    public async Task<Blog> CreateAsync(BlogCreateDto dto)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var imageUrl = await _fileService.SaveImageAsync(dto.Image, "Blogs");
        Blog blog = new Blog
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Subtitle = dto.Subtitle,
            Description = dto.Description,
            ImageUrl = imageUrl,
        };
        await _context.AddAsync(blog);
        await _context.SaveChangesAsync();
        return blog;
    }

    public async Task DeleteAsync(Guid id)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.Blogs.FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Blog tapılmadı.");

        if (!string.IsNullOrEmpty(data.ImageUrl))
        {
            await _fileService.DeleteImageAsync(data.ImageUrl);
        }
        _context.Blogs.Remove(data);
        await _context.SaveChangesAsync();
    }

    public Task<List<BlogGetAllDto>> GetAllAsync(bool isDeleted, bool isActive)
    {
        return _context.Blogs
            .Where(x => x.IsDeleted == isDeleted && x.IsActive == isActive)
            .Select(x => new BlogGetAllDto
            {
                Id = x.Id,
                Title = x.Title,
                Subtitle = x.Subtitle,
                Image = x.ImageUrl
            }).ToListAsync();
    }

    public async Task<List<BlogGetAllDto>> GetWithPagination(int take, int page, bool isDeleted, bool isActive)
    {
        page = Math.Max(page, 1);
        take = Math.Clamp(take, 1, 100);
        return await _context.Blogs
            .Where(x => x.IsDeleted == isDeleted && x.IsActive == isActive)
            .Skip((page - 1) * take)
            .Take(take)
            .Select(x => new BlogGetAllDto
            {
                Id = x.Id,
                Image = x.ImageUrl,
                Title = x.Title,
                Subtitle = x.Subtitle,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt
            }).ToListAsync();
    }

    public async Task<BlogGetByIdDto> GetByIdAsync(Guid id)
    {
        var data = await _context.Blogs.FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Blog tapılmadı.");
        return new BlogGetByIdDto
        {
            Id = data.Id,
            Image = data.ImageUrl,
            Description = data.Description,
            Subtitle = data.Subtitle,
            Title = data.Title,
        };
    }

    public async Task<Blog> UpdateAsync(Guid id, BlogUpdateDto dto)
    {
        var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.Blogs.FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Blog tapılmadı.");

        var oldImage = data.ImageUrl;
        var newImage = dto.Image is null ? null : await _fileService.SaveImageAsync(dto.Image, "Blogs");
        if (newImage is not null)
            data.ImageUrl = newImage;
        data.Title = dto.Title;
        data.Subtitle = dto.Subtitle;
        data.Description = dto.Description;
        await _context.SaveChangesAsync();

        if (newImage is not null && !string.IsNullOrEmpty(oldImage))
            await _fileService.DeleteImageAsync(oldImage);
        return data;
    }

    public async Task<bool> ToggleVisibilityAsync(Guid id)
    {
        var currentUserId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var data = await _context.Blogs.FirstOrDefaultAsync(x => x.Id == id);
        if (data is null) throw new NotFoundException("Məhsul tapılmadı.");

        data.IsActive = !data.IsActive;
        await _context.SaveChangesAsync();

        return data.IsActive;
    }
}