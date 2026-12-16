using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.DTOs.Auth;
using PalidArt.Admin.BL.Services.Abstracts.Internal;

namespace PalidArt.Admin.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("sign-in")]
    [AllowAnonymous]
    public async Task<IActionResult> SignIn([FromBody] SignInDTO userSignInDTO)
    {
        var response = await _authService.SignInAsync(userSignInDTO);
        return Ok(response);
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromForm] string refreshToken)
    {
        var response = await _authService.SignInWithRefreshTokenAsync(refreshToken);
        return Ok(response);
    }
    #region Logout
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var response = await _authService.LogoutAsync();
        return Ok(response);
    }
    #endregion
}