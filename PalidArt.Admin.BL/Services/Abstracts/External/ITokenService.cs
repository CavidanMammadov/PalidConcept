using PalidArt.Admin.BL.DTOs.Token;
using System.Security.Claims;

namespace PalidArt.Admin.BL.Services.Abstracts.External;

public interface ITokenService
{
    AccessTokenDTO CreateToken(List<Claim> claims);
}
