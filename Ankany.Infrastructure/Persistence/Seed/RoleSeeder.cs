// Ankany.Infrastructure/Persistence/Seed/RoleSeeder.cs
using Ankany.Application.Common;
using Ankany.Application.Entities;
using Microsoft.AspNetCore.Identity;

namespace Ankany.Infrastructure.Persistence.Seed;

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
    {
        string[] roles = { Roles.Logistique, Roles.Professeur, Roles.Association };

        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
            }
        }
    }
}