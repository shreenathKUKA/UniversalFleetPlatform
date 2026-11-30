using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using UFP.Modules.Identity.Application.Interfaces;
using UFP.Modules.Identity.Contracts.Authentication;
using UFP.Modules.Identity.Domain.Entities;
using UFP.Modules.Identity.Infrastructure.Identity;
using UFP.Modules.Identity.Infrastructure.Persistence;

namespace UFP.Modules.Identity.Infrastructure.Authentication
{
    
        
        // -----------------------------------Class---------------------------------------------------------------------------------------

    public sealed class IdentityService : IIdentityService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly UserManager<ApplicationUser> _userManager; 

        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly UFPIdentityDbContext _dbContext;
        
        
        // -----------------------------------Constructor---------------------------------------------------------------------------------------


        public IdentityService( ICurrentUserService currentUserService,UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, UFPIdentityDbContext dbContext)
        {
            _currentUserService = currentUserService;
            _userManager = userManager;     
            _signInManager = signInManager;
            _dbContext = dbContext;
        }



        

        
        // -----------------------------------Login Method---------------------------------------------------------------------------------------


        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if(user == null)
            {
                await CreateAuditAsync(request.Email,"Login",false,"User not found");
                return new LoginResponse(false, "Invalid email or password.");
            }

            if (!user.IsActive)
            {
                await CreateAuditAsync(request.Email,"Login",false,"User is inactive");
                return new LoginResponse(false, "User is inactive.");
            }

            var result = await _signInManager.PasswordSignInAsync(user, request.Password, request.RememberMe,lockoutOnFailure: true);
            {
                if(!result.Succeeded)
                {
                    await CreateAuditAsync(request.Email,"Login",false,"Invalid password");
                    return new LoginResponse(false, "Invalid email or password.");
                }

                user.LastLoginAtUtc = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                await CreateAuditAsync(request.Email,"Login",true,"Login successful");
                return new LoginResponse(true, "Login successful.");
            }

        }


        // -----------------------------------logout Method---------------------------------------------------------------------------------------

        public async Task LogoutAsync()
        {
            var email = _currentUserService.Email;
            await _signInManager.SignOutAsync();

            if(!string.IsNullOrWhiteSpace(email))
            {
                await CreateAuditAsync(email,"Logout",true,"Logout successful");
            }
        }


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
            throw new NotImplementedException();
        }


        
        // -----------------------------------Get Current User Method---------------------------------------------------------------------------------------


        public async Task<CurrentUserResponse?> GetCurrentUserAsync()
        {
            throw new NotImplementedException();
        }

    }
    



}