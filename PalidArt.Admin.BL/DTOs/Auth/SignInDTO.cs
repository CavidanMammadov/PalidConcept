namespace PalidArt.Admin.BL.DTOs.Auth;
public class SignInDTO
{
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string Password { get; set; } = null!;
}
