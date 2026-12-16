using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.Common.Helpers;
using PalidArt.Admin.BL.Common.Wrappers;
using PalidArt.Admin.BL.DTOs.Auth;
using PalidArt.Admin.BL.Exceptions;
using PalidArt.Admin.BL.Exceptions.Common;
using PalidArt.Admin.BL.Extensions;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities.Identity;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.BL.Services.Implements.Internal;

public class AuthService : IAuthService
{
    private readonly PalidArtDbContext _context;
    private readonly DbSet<AdminUser> _adminUsers;
    private readonly IHasher _hasher;
    private readonly ITokenService _tokenService;
    private readonly ICurrentUserService _currentUserService;

    public AuthService(
        PalidArtDbContext context,
        IHasher hasher,
        ITokenService tokenService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _adminUsers = _context.Set<AdminUser>();
        _hasher = hasher;
        _tokenService = tokenService;
        _currentUserService = currentUserService;
    }

    #region SignIn
    public async Task<Response<SignInResponseDTO>> SignInAsync(SignInDTO signInDTO)
    {
        if (string.IsNullOrEmpty(signInDTO.Email))
            throw new InvalidUserCredentialsException("Daxil edilən məlumatlar yanlışdır.");

        var user = await _adminUsers.FirstOrDefaultAsync(u => u.Email == signInDTO.Email.Trim().ToLower());

        if (user is null)
            throw new InvalidUserCredentialsException();

        if (!user.IsActive)
            throw new UserIsNotActiveException("İstifadəçi deaktivdir.");

        #region VerifyPassword
        var isVerifiedPassword = _hasher.VerifyHashedData(signInDTO.Password, user.PasswordHash);
        #endregion

        #region LoginAttempt
        if (user.BlockExpireDate != null && DateTime.Now < user.BlockExpireDate)
        {
            var blockDuration = user.BlockExpireDate.Value - DateTime.Now;
            throw new UserBlockedException(blockDuration);
        }

        if (!isVerifiedPassword)
        {
            user.SignInAttemptCount++;
            if (user.SignInAttemptCount == 3)
            {
                user.SignInAttemptCount = 0;
                user.BlockExpireDate = DateTime.Now.AddHours(1);
                await _context.SaveChangesAsync();

                var blockDuration = user.BlockExpireDate.Value - DateTime.Now;
                throw new UserBlockedException(blockDuration);
            }

            await _context.SaveChangesAsync();
            throw new InvalidUserCredentialsException();
        }
        user.BlockExpireDate = null;
        user.SignInAttemptCount = 0;
        #endregion

        #region AccessToken
        var claims = user.GetUserClaims();
        var accessToken = _tokenService.CreateToken(claims);
        user.RefreshToken = accessToken.RefreshToken;
        user.RefreshTokenExpiredAt = accessToken.RefreshTokenExpiredAt;
        #endregion

        var signInResponseDTO = new SignInResponseDTO()
        {
            Name = $"{user.Name}",
            RefreshToken = accessToken.RefreshToken,
            AccessToken = accessToken.Token,
            AccessTokenExpireAt = accessToken.ExpiredAt
        };

        int rows = await _context.SaveChangesAsync();
        if (rows == 0)
            throw new NoOperationExecutedException(ExceptionMessages.NoOperationExecuted("İstifadəçi", "Daxil ol"));

        var response = Response<SignInResponseDTO>.GetSuccessResponse(signInResponseDTO, "İstifadəçi uğurla sistemə giriş etdi.");
        return response;
    }


    public async Task<Response<SignInResponseDTO>> SignInWithRefreshTokenAsync(string token)
    {
        var user = await _adminUsers.FirstOrDefaultAsync(u => u.RefreshToken == token && u.RefreshTokenExpiredAt > DateTime.UtcNow);

        if (user is null)
            throw new InvalidUserCredentialsException("Token yanlışdır");

        if (!user.IsActive)
            throw new UserIsNotActiveException("İstifadəçi deaktivdir.");

        #region AccessToken
        var claims = user.GetUserClaims();
        var accessToken = _tokenService.CreateToken(claims);
        user.RefreshToken = accessToken.RefreshToken;
        user.RefreshTokenExpiredAt = accessToken.RefreshTokenExpiredAt;
        #endregion



        int rows = await _context.SaveChangesAsync();
        if (rows == 0)
            throw new NoOperationExecutedException(ExceptionMessages.NoOperationExecuted("İstifadəçi", "Token ilə daxil ol"));

        SignInResponseDTO signInResponse = new()
        {
            Name = $"{user.Name}",
            AccessToken = accessToken.Token,
            AccessTokenExpireAt = accessToken.ExpiredAt,
            RefreshToken = accessToken.RefreshToken,
        };

        var response = Response<SignInResponseDTO>.GetSuccessResponse(signInResponse, "İstifadəçi uğurla sistemə giriş etdi.");

        return response;
    }
    #endregion
    #region Logout
    public async Task<Response<NoContent>> LogoutAsync()
    {
        var subIdStr = _currentUserService.UserId;

        if (string.IsNullOrEmpty(subIdStr) || !Guid.TryParse(subIdStr, out var subId))
            throw new NotFoundException("İstifadəçi sessiyası tapılmadı.");

        var user = await _adminUsers.FirstOrDefaultAsync(u => u.Id == subId);
        if (user is null)
            throw new NotFoundException("İstifadəçi tapılmadı.");

        user.RefreshToken = null;
        user.RefreshTokenExpiredAt = null;

        int rows = await _context.SaveChangesAsync();
        if (rows == 0)
            throw new NoOperationExecutedException(ExceptionMessages.NoOperationExecuted("İstifadəçi", "Sistemdən çıxış"));

        return Response<NoContent>.GetSuccessResponse(default, "İstifadəçi uğurla sistemdən çıxış etdi.");
    }
    #endregion
}
