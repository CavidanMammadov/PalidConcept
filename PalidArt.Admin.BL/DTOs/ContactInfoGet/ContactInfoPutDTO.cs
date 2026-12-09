namespace PalidArt.Admin.BL.DTOs.ContactInfoGet;
public class ContactInfoPutDTO
{
    public List<string> PhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Address { get; set; }
    public List<string>? InstagramLink { get; set; }
    public string? FacebookLink { get; set; }
    public string? LinkedInLink { get; set; }
    public string? YoutubeLink { get; set; }
}
