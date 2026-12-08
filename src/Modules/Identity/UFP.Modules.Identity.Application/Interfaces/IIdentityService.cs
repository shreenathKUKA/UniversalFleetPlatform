using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UFP.Modules.Identity.Contracts.Authentication;

namespace UFP.Modules.Identity.Application.Interfaces
{
    public interface IIdentityService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);

        Task LogoutAsync();

        Task<CurrentUserResponse?> GetCurrentUserAsync();

        Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);

        Task<RefreshTokenResponse?> RefreshTokenAsync(RefreshTokenRequest request);

    }
}