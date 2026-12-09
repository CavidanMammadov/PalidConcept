namespace PalidArt.Admin.BL.DTOs.TeamMember;

public class TeamMemberGetByIdDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Position { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
