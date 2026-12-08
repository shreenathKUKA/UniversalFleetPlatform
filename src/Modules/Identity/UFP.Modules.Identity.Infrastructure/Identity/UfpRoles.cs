

namespace UFP.Modules.Identity.Infrastructure.Identity
{
    public static class UfpRoles
    {
        public const string SuperAdministrator = "SuperAdministrator";
        public const string Administrator = "Administrator";

        public const string SubAdministrator = "SubAdministrator";

        public const string IntegrationEngineer = "IntegrationEngineer";

        public const string WarehouseManager = "WarehouseManager";

        public const string Maintenance = "Maintenance";

        public const string Operator = "Operator";

        public const string Viewer = "Viewer";

        public const string Service = "Service";

        public static readonly string[] All =
        [
            SuperAdministrator,
        Administrator,
        SubAdministrator,
        IntegrationEngineer,
        WarehouseManager,
        Maintenance,
        Operator,
        Viewer,
        Service
        ];
    }
}











// // This method runs the full seeding process.
// public async Task SeedAsync()
// {
//     // First, make sure all required roles exist.
//     // This method is awaited, so it must finish before the next line runs.
//     await SeedRolesAsync();

//     // After the roles are ready, create the Super Admin account if needed.
//     await SeedSuperAdminAsync();
// }


// // Creates any roles from UfpRoles.All that do not already exist.
// private async Task SeedRolesAsync()
// {
//     // Go through each role name in the predefined list.
//     // For example: "SuperAdmin", "Admin", "Operator".
//     foreach (var role in UfpRoles.All)
//     {
//         // Ask the database-backed RoleManager whether this role exists.
//         // await waits for the check to finish before evaluating the if.
//         if (!await _roleManager.RoleExistsAsync(role))
//         {
//             // The role does not exist, so ask RoleManager to create it.
//             await _roleManager.CreateAsync(
//                 new ApplicationRole
//                 {
//                     // Set the new role's name to the current role name.
//                     Name = role
//                 });
//         }
//     }
// }


// // Creates the initial Super Admin account if it does not already exist.
// private async Task SeedSuperAdminAsync()
// {
//     // Read the admin email from configuration, such as appsettings.json
//     // or another configured settings source.
//     var email = _configuration["SeedAdmin:Email"];

//     // Read the admin password from configuration.
//     var password = _configuration["SeedAdmin:Password"];

//     // If no email is configured, stop this method.
//     if (string.IsNullOrWhiteSpace(email))
//     {
//         return;
//     }

//     // If no password is configured, stop this method.
//     if (string.IsNullOrWhiteSpace(password))
//     {
//         return;
//     }

//     // Search for an existing user with this email.
//     // await waits for the database lookup to finish.
//     var existingUser = await _userManager.FindByEmailAsync(email);

//     // If a user with this email already exists, do not create another one.
//     if (existingUser is not null)
//     {
//         return;
//     }

//     // Create an in-memory ApplicationUser object.
//     // It has not been saved to the database yet.
//     var superAdmin = new ApplicationUser
//     {
//         // Assign a new GUID as this user's ID.
//         Id = Guid.NewGuid(),

//         // Use the email as the username.
//         UserName = email,

//         // Set the user's email address.
//         Email = email,

//         // Set the display name shown by the application.
//         DisplayName = "System Super Administrator",

//         // Mark the email as confirmed.
//         EmailConfirmed = true,

//         // Mark this account as active in your application.
//         IsActive = true,

//         // Indicate that the user must change their password.
//         MustChangePassword = true
//     };

//     // Ask UserManager to create the user and store the password securely.
//     // Identity handles password hashing; it should not store the raw password.
//     var result = await _userManager.CreateAsync(
//         superAdmin,
//         password);

//     // If Identity could not create the account, stop and report the errors.
//     if (!result.Succeeded)
//     {
//         // Get the descriptions of all errors, join them with commas,
//         // and throw an exception so the failure is visible to the caller.
//         throw new InvalidOperationException(
//             string.Join(
//                 ", ",
//                 result.Errors.Select(
//                     x => x.Description)));
//     }

//     // Add the newly created user to the SuperAdmin role.
//     await _userManager.AddToRoleAsync(
//         superAdmin,
//         UfpRoles.SuperAdmin);
// }