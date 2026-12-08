using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UFP.Modules.Identity.Application.Interfaces;
using UFP.Modules.Identity.Contracts.Authentication;
using UFP.Modules.Identity.Domain.Entities;
using UFP.Modules.Identity.Infrastructure.Identity;
using UFP.Modules.Identity.Infrastructure.Persistence;
using UFP.Modules.Identity.Infrastructure.Security;
using src.BuildingBlocks.UFP.Caching.Abstractions;

namespace UFP.Modules.Identity.Infrastructure.Authentication
{


    // -----------------------------------Class---------------------------------------------------------------------------------------

    public sealed class IdentityService : IIdentityService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly UFPIdentityDbContext _dbContext;

        private readonly IJwtTokenGenerator _JwtTokenGenerator;

        private readonly IGenerateRefreshToken _generateRefreshToken;
        private readonly ITokenRevocationService _tokenRevocationService;
        private readonly JwtOptions _jwtOptions;

        // -----------------------------------Constructor---------------------------------------------------------------------------------------


        public IdentityService(ICurrentUserService currentUserService, UserManager<ApplicationUser> userManager, UFPIdentityDbContext dbContext, IJwtTokenGenerator jwtTokenGenerator, IGenerateRefreshToken generateRefreshToken, ITokenRevocationService tokenRevocationService, IOptions<JwtOptions> jwtOptions)
        {
            _currentUserService = currentUserService;
            _userManager = userManager;
            _dbContext = dbContext;
            _JwtTokenGenerator = jwtTokenGenerator;
            _generateRefreshToken = generateRefreshToken;
            _tokenRevocationService = tokenRevocationService;
            _jwtOptions = jwtOptions.Value;
        }






        // -----------------------------------Login Method---------------------------------------------------------------------------------------


        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);


            if (user == null)
            {
                await CreateAuditAsync(request.Email, "Login", false, "User not found");
                return new LoginResponse(false, "Invalid email or password.", null, null, null);
            }

            if (!user.IsActive)
            {
                await CreateAuditAsync(request.Email, "Login", false, "User is inactive");
                return new LoginResponse(false, "User is inactive.", null, null, null);
            }

            var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!validPassword)
            {
                await CreateAuditAsync(request.Email, "Login", false, "Invalid password");
                return new LoginResponse(false, "Invalid email or password.", null, null, null);
            }
            user.LastLoginAtUtc = DateTimeOffset.UtcNow;
            await _userManager.UpdateAsync(user);

            var roles = await _userManager.GetRolesAsync(user);

            var generatedToken = _JwtTokenGenerator.GenerateToken(user, roles);

            var generatedRefreshToken = _generateRefreshToken.RefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = generatedRefreshToken,
                ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenExpirationDays)
            };

            _dbContext.RefreshTokens.Add(refreshTokenEntity);
            await _dbContext.SaveChangesAsync();


            await CreateAuditAsync(request.Email, "Login", true, null);
            return new LoginResponse(
                true,
                "Login successful.",
                generatedToken.AccessToken,
                generatedRefreshToken, // This is a placeholder. You should store the generated refresh token securely.
                generatedToken.ExpiresAtUtc);
        }




        // -----------------------------------logout Method---------------------------------------------------------------------------------------

        public async Task LogoutAsync()
        {
            var email = _currentUserService.Email;
            var userId =_currentUserService.UserId;


            if (string.IsNullOrWhiteSpace(email))
            {
                return; 
            }
                

            if (userId is not null)
            {
                var tokens =
                    _dbContext.RefreshTokens
                        .Where(x =>
                            x.UserId == userId &&
                            x.RevokedAtUtc == null);
                foreach (var token in tokens)
                {
                    token.RevokedAtUtc =
                        DateTimeOffset.UtcNow;
                }
                await _dbContext.SaveChangesAsync();
            }

            // Redies Token Revocation-----------------------------------------------


            var jti = _currentUserService.jti;
            var accessTokenExpiresAtUtc = _currentUserService.AccessTokenExpiresAtUtc;
            if (!string.IsNullOrWhiteSpace(jti) && accessTokenExpiresAtUtc is not null)
            {
                await _tokenRevocationService.RevokeTokenAsync(jti, accessTokenExpiresAtUtc.Value);
            }


                await CreateAuditAsync(email, "Logout", true, "Logout successful");
        }

            //redis revocation
            
        


        // -----------------------------------Audit log Assignment--------------------------------------------------------------------------------------


        private async Task CreateAuditAsync(string email, string action, bool success, string? failureReason)
        {
            var audit = new AuthenticationAudit
            {
                Id = Guid.NewGuid(),

                Email = email,

                Action = action,

                Success = success,

                FailureReason = failureReason,

                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            await _dbContext.AuthenticationAudits
                .AddAsync(audit);

            await _dbContext.SaveChangesAsync();
        }

        // -----------------------------------Change Password Method---------------------------------------------------------------------------------------

        public async Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
        {


            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user is null)
            {
                return false;
            }

            var result =
                await _userManager.ChangePasswordAsync(
                    user,
                    currentPassword,
                    newPassword);

            if (!result.Succeeded)
            {
                await CreateAuditAsync(
                    user.Email ?? string.Empty,
                    "ChangePassword",
                    false,
                    string.Join(
                        ", ",
                        result.Errors.Select(
                            x => x.Description)));

                return false;
            }

            user.MustChangePassword = false;

            await _userManager.UpdateAsync(user);

            await CreateAuditAsync(
                user.Email ?? string.Empty,
                "ChangePassword",
                true,
                null);

            return true;
        }



        // -----------------------------------Get Current User Method---------------------------------------------------------------------------------------


        public async Task<CurrentUserResponse?> GetCurrentUserAsync()
        {
            if (_currentUserService.UserId is null)
            {
                return null;
            }

            var user =
                await _userManager.FindByIdAsync(
                    _currentUserService.UserId.Value.ToString());

            if (user is null)
            {
                return null;
            }

            var roles =
                await _userManager.GetRolesAsync(user);

            return new CurrentUserResponse(
                user.Id,
                user.Email ?? string.Empty,
                user.DisplayName,
                roles.ToArray(),
                user.MustChangePassword);
        }



        // -----------------------------------Refresh Token Method---------------------------------------------------------------------------------------
        public async Task<RefreshTokenResponse?> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var token = await _dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.Token == request.RefreshToken);

            if (token is null)
            {
                return null;
            }

            if (token.RevokedAtUtc is not null)
            {
                return null;
            }

            if (token.ExpiresAtUtc <= DateTimeOffset.UtcNow)
            {
                return null;
            }

            var user =
                await _userManager.FindByIdAsync(
                    token.UserId.ToString());

            if (user is null)
            {
                return null;
            }

            var roles =
                await _userManager.GetRolesAsync(user);

            var newAccessToken =
                _JwtTokenGenerator.GenerateToken(
                    user,
                    roles);

            var newRefreshToken =
                _generateRefreshToken.RefreshToken();

            token.RevokedAtUtc =
                DateTimeOffset.UtcNow;

            _dbContext.RefreshTokens.Add(
                new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Token = newRefreshToken,
                    ExpiresAtUtc =
                        DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenExpirationDays)
                });

            await _dbContext.SaveChangesAsync();

            return new RefreshTokenResponse(
                newAccessToken.AccessToken,
                newRefreshToken,
                newAccessToken.ExpiresAtUtc);
        }

    }
}




