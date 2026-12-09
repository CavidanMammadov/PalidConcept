using Microsoft.AspNetCore.Http;

namespace PalidArt.Admin.BL.DTOs.TeamMember;

public class TeamMemberCreateDto
{
    public string FullName { get; set; } = null!;
    public string Position { get; set; } = null!;
    public IFormFile Image { get; set; } = null!;
}
