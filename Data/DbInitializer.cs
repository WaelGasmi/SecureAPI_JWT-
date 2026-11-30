using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecureAPI_JWT.Models;
using SecureAPI_JWT.Services;

namespace SecureAPI_JWT.Data
{
    /// <summary>
    /// Applique les migrations et crée les rôles de départ.
    /// Le compte admin facilite le test de [Authorize(Roles = "admin")] sans créer le rôle à la main.
    /// </summary>
    public static class DbInitializer
    {
        public const string AdminEmail = "admin@gmail.com";
        public const string AdminPassword = "Admin.123";

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { AuthService.UserRole, AuthService.AdminRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            if (await userManager.FindByEmailAsync(AdminEmail) is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    FirstName = "System",
                    LastName = "Admin"
                };

                var result = await userManager.CreateAsync(admin, AdminPassword);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, AuthService.AdminRole);
            }
        }
    }
}
