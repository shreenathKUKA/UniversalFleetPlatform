using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using UFP.Modules.Identity.Infrastructure.Identity;

namespace UFP.Modules.Identity.Infrastructure.Seed
{
    public sealed class IdentitySeeder
    {

        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        // Constructor
        public IdentitySeeder(RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _configuration = configuration;
        }
        
        public async Task SeedAsync()
        {
            // Seed/create roles
            await SeedRolesAsync();

            // Seed/create Admin
            await SeedSuperAdministratorAsync();
        }

        private async Task SeedRolesAsync()
        {
            foreach(var role in UfpRoles.All)
            {
                if(!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new ApplicationRole { Name = role });
                }
            }
            
        }

        private async Task SeedSuperAdministratorAsync()
        {
            var email = _configuration["SeedSuperAdmin : Email"];
            var password = _configuration["SeedSuperAdmin : Password"];


            if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("SeedSuperAdmin credentials are not configured properly.");
            }


            var existingSuperAdmin = await _userManager.FindByEmailAsync(email);
            if(existingSuperAdmin == null)
            {
                var superAdminUser = new ApplicationUser
                {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                DisplayName = "System Super-Administrator",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = false 
                };


                var result = await _userManager.CreateAsync(superAdminUser, password);




                if(!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create Super Administrator user: {errors}");
                }

                await _userManager.AddToRoleAsync(superAdminUser, UfpRoles.SuperAdministrator);
                
                            



            
            }
        }
    }
}