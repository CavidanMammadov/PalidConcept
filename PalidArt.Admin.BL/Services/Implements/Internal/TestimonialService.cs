using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.DTOs.Testimonial;
using PalidArt.Admin.BL.Exceptions.Common;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.BL.Services.Implements.Internal;
public class TestimonialService : ITestimonialService
{
    private readonly PalidArtDbContext _context;

    private readonly ICurrentUserService _currentUserService;

    public TestimonialService(PalidArtDbContext context, ICurrentUserService currentUserService )
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<List<TestimonialGetAllDto>> GetAllTestimonialsAsync()
    {
        var testimonialsData = await _context.Set<Testimonial>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(t => new
            {
                t.Id,
                t.FullName,
                t.City,
                t.Comment,
                t.Rating
            })
            .ToListAsync();

        return testimonialsData.Select(t => new TestimonialGetAllDto
        {
            Id = t.Id,
            FullName = t.FullName,
            City = t.City,
            Comment = t.Comment,
            Rating = t.Rating,
            Initials = string.IsNullOrWhiteSpace(t.FullName)
                ? string.Empty
                : string.Join("", t.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                            .Select(x => x[0])).ToUpper()
        }).ToList();
    }      
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var exists = await _context.Set<Testimonial>()
            .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);

        if (!exists)
            throw new NotFoundException("Testimonial tapılmadı.");

        await _context.Set<Testimonial>()
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.IsDeleted, true),
                cancellationToken);
    }
}

