using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.DTOs.Slider;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;
using PalidArt.Admin.BL.Exceptions.Common;
namespace PalidArt.Admin.BL.Services.Implements.Internal
{
    public class SliderService : ISliderService
    {
        private readonly PalidArtDbContext _context;
        private readonly IFileService _file;
        private readonly ICurrentUserService _currentUserService;
        public SliderService(PalidArtDbContext context, IFileService file, ICurrentUserService currentUserService)
        {
            _context = context;
            _file = file;
            _currentUserService = currentUserService;
        }

        public async Task<Slider> CreateAsync(SliderCreateDto dto)
        {
            var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

            string imageUrl = await _file.SaveImageAsync(dto.Image, "Sliders");
            Slider slider = new Slider
            {
                Title = dto.Title,
                Subtitle = dto.Subtitle,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false

            };
            await _context.Sliders.AddAsync(slider);
            await _context.SaveChangesAsync();
            return slider;

        }

        public async Task DeleteAsync(Guid id)
        {
            var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

            var data = await _context.Sliders.FindAsync(id);
            if (data is null) throw new NotFoundException("Seyfe tapılmadı.");
            await _file.DeleteImageAsync(data.ImageUrl!);
            _context.Sliders.Remove(data);
            await _context.SaveChangesAsync();
        }

        public async Task<List<SliderGetAllDto>> GetAll(bool isDeleted = false, bool isActive = true)
        {
            return await _context.Sliders
                .Where(x => x.IsDeleted == isDeleted && x.IsActive == isActive)
                .Select(x => new SliderGetAllDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    SubTitle = x.Subtitle,
                    ImageUrl = x.ImageUrl
                }).ToListAsync();
        }

        public async Task<SliderGetByIdDto?> GetById(Guid id)
        {
            
            return await _context.Sliders
                .Where(x => x.Id == id)
                .Select(x => new SliderGetByIdDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    SubTitle = x.Subtitle,
                    ImageUrl = x.ImageUrl,
                    CreatedAt = x.CreatedAt,
                    IsDeleted = x.IsDeleted
                }).FirstOrDefaultAsync();

        }

        public async Task<Slider> UpdateAsync(Guid id, SliderUpdateDto dto)
        {
            var currentUserId = _currentUserService.UserId
           ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

            var data = await _context.Sliders.FindAsync(id);
            if (data is null) throw new NotFoundException("Seyfe tapılmadı.");
            string oldImageUrl = data.ImageUrl!;
            string? newImageUrl = dto.Image is null ? null : await _file.SaveImageAsync(dto.Image, "Sliders");
            if (newImageUrl is not null)
                data.ImageUrl = newImageUrl;
            data.Title = dto.Title;
            data.Subtitle = dto.Subtitle;
            await _context.SaveChangesAsync();

            if (newImageUrl is not null && !string.IsNullOrEmpty(oldImageUrl))
                await _file.DeleteImageAsync(oldImageUrl);
            return data;

        }

        public async Task<bool> ToggleVisibilityAsync(Guid id)
        {
            var currentUserId = _currentUserService.UserId
                ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

            var data = await _context.Sliders.FirstOrDefaultAsync(x => x.Id == id);
            if (data is null) throw new NotFoundException("Məhsul tapılmadı.");

            data.IsActive = !data.IsActive;
            await _context.SaveChangesAsync();

            return data.IsActive;
        }
    }
}
