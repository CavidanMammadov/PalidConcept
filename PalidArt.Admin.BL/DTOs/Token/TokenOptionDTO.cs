namespace PalidArt.Admin.BL.DTOs.Token;
public class TokenOptionDTO
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecurityKey { get; set; } = string.Empty;
    public int TokenExpiration { get; set; }
}