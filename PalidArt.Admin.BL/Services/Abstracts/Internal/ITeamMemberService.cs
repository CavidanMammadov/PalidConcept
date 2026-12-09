using PalidArt.Admin.BL.DTOs.TeamMember;
using PalidArt.Admin.Core.Entities;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal;

public interface ITeamMemberService
{
    Task<TeamMember> CreateAsync(TeamMemberCreateDto dto);
    Task<TeamMember> UpdateAsync(Guid id, TeamMemberUpdateDto dto);
    Task DeleteAsync(Guid id);
    Task<bool> ToggleVisibilityAsync(Guid id);
    Task<List<TeamMemberGetAllDto>> GetAll(bool isDeleted = false, bool isActive = true);
    Task<TeamMemberGetByIdDto> GetById(Guid id);
}
