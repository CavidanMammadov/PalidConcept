using PalidArt.Admin.BL.Common.Authorization;
using PalidArt.Admin.Core.Entities.Identity;
using System.Security.Claims;

namespace PalidArt.Admin.BL.Extensions;
public static class AdminUserExtensions
{
    public static List<Claim> GetUserClaims(this AdminUser user)
    {
        List<Claim> claims = new()
        {
            new Claim(UserClaims.Id, user.Id.ToString()),
            new Claim(UserClaims.Email, user.Email ?? string.Empty),
            new Claim(UserClaims.FullName, $"{user.Name}"),
            new Claim(UserClaims.SecurityStamp, user.SecurityStamp ?? string.Empty)
        };

        return claims;
    }
}