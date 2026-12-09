using Microsoft.AspNetCore.Http.HttpResults;
using PalidArt.Admin.BL.Common.Wrappers;
using PalidArt.Admin.BL.DTOs.Auth;
namespace PalidArt.Admin.BL.Services.Abstracts.Internal;
public interface IAuthService
{
    Task<Response<SignInResponseDTO>> SignInAsync(SignInDTO signInDTO);
    Task<Response<SignInResponseDTO>> SignInWithRefreshTokenAsync(string token);
    Task<Response<NoContent>> LogoutAsync();
}
