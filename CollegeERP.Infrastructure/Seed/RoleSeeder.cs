using CollegeERP.Shared.Constants;
using Microsoft.AspNetCore.Identity;

namespace CollegeERP.Infrastructure.Seed;

public static class RoleSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles =
        {
            Roles.Admin,
            Roles.Faculty,
            Roles.Student,
            Roles.Accountant
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}