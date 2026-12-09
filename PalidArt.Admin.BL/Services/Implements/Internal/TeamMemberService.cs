using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.DTOs.TeamMember;
using PalidArt.Admin.BL.Exceptions.Common;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.BL.Services.Implements.Internal;

public class TeamMemberService : ITeamMemberService
{
    private const string Folder = "TeamMembers";

    private readonly PalidArtDbContext _context;
    private readonly IFileService _file;
    private readonly ICurrentUserService _currentUserService;

    public TeamMemberService(PalidArtDbContext context, IFileService file, ICurrentUserService currentUserService)
    {
        _context = context;
        _file = file;
        _currentUserService = currentUserService;
    }

    public async Task<TeamMember> CreateAsync(TeamMemberCreateDto dto)
    {
        _ = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var imageUrl = await _file.SaveImageAsync(dto.Image, Folder);

        var member = new TeamMember
        {
            FullName = dto.FullName.Trim(),
            Position = dto.Position.Trim(),
            ImageUrl = imageUrl,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        await _context.TeamMembers.AddAsync(member);
        await _context.SaveChangesAsync();
        return member;
    }

    public async Task<TeamMember> UpdateAsync(Guid id, TeamMemberUpdateDto dto)
    {
        _ = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var member = await _context.TeamMembers.FindAsync(id)
            ?? throw new NotFoundException("Komanda üzvü tapılmadı.");

        member.FullName = dto.FullName.Trim();
        member.Position = dto.Position.Trim();

        string? oldImageUrl = null;
        if (dto.Image is not null)
        {
            oldImageUrl = member.ImageUrl;
            member.ImageUrl = await _file.SaveImageAsync(dto.Image, Folder);
        }

        await _context.SaveChangesAsync();

        if (!string.IsNullOrEmpty(oldImageUrl))
            await _file.DeleteImageAsync(oldImageUrl);

        return member;
    }

    public async Task DeleteAsync(Guid id)
    {
        _ = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var member = await _context.TeamMembers.FindAsync(id)
            ?? throw new NotFoundException("Komanda üzvü tapılmadı.");

        var imageUrl = member.ImageUrl;
        _context.TeamMembers.Remove(member);
        await _context.SaveChangesAsync();

        if (!string.IsNullOrEmpty(imageUrl))
            await _file.DeleteImageAsync(imageUrl);
    }

    public async Task<bool> ToggleVisibilityAsync(Guid id)
    {
        _ = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var member = await _context.TeamMembers.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException("Komanda üzvü tapılmadı.");

        member.IsActive = !member.IsActive;
        await _context.SaveChangesAsync();
        return member.IsActive;
    }

    public async Task<List<TeamMemberGetAllDto>> GetAll(bool isDeleted = false, bool isActive = true)
    {
        return await _context.TeamMembers
            .Where(x => x.IsDeleted == isDeleted && x.IsActive == isActive)
            .OrderBy(x => x.CreatedAt)
            .Select(x => new TeamMemberGetAllDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Position = x.Position,
                ImageUrl = x.ImageUrl
            }).ToListAsync();
    }

    public async Task<TeamMemberGetByIdDto> GetById(Guid id)
    {
        return await _context.TeamMembers
            .Where(x => x.Id == id)
            .Select(x => new TeamMemberGetByIdDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Position = x.Position,
                ImageUrl = x.ImageUrl,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt
            }).FirstOrDefaultAsync()
            ?? throw new NotFoundException("Komanda üzvü tapılmadı.");
    }
}
