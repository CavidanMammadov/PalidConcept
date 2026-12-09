namespace PalidArt.Admin.BL.DTOs.Token;
public class AccessTokenDTO
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiredAt { get; set; }

    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiredAt { get; set; }
}
