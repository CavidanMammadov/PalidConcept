using Microsoft.AspNetCore.Http;

namespace PalidArt.Admin.BL.DTOs.TeamMember;

public class TeamMemberUpdateDto
{
    public string FullName { get; set; } = null!;
    public string Position { get; set; } = null!;
    // Boş buraxılarsa mövcud şəkil saxlanılır
    public IFormFile? Image { get; set; }
}
