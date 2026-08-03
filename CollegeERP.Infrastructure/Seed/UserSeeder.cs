using CollegeERP.Infrastructure.Identity;
using CollegeERP.Shared.Constants;
using Microsoft.AspNetCore.Identity;

namespace CollegeERP.Infrastructure.Seed;

public static class UserSeeder
{
    public static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
    {
        const string username = "charankunuru";
        const string email = "Charangoundkunuru@gmail.com";

        var user = await userManager.FindByNameAsync(username);

        if (user != null)
            return;

        user = new ApplicationUser
        {
            UserName = username,
            Email = email,
            FullName = "Charan Kunuru",
            EmailConfirmed = true,
            IsActive = true,
            MustChangePassword = false
        };

        var result = await userManager.CreateAsync(user, "Charan#123");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, Roles.Admin);
        }
    }
}