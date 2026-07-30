using Ankany.Application.Entities;
using Microsoft.AspNetCore.Identity;

namespace Ankany.Infrastructure.Persistence;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(
        RoleManager<ApplicationRole> roleManager)
    {
        string[] roles =
        {
            "Admin",
            "Etudiant",
            "Enseignant"
        };

        foreach (var role in roles)
        {
            Console.WriteLine($"Vérification du rôle : {role}");

            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new ApplicationRole { Name = role }
                );

                if (result.Succeeded)
                {
                    Console.WriteLine($"Créé : {role}");
                }
                else
                {
                    Console.WriteLine($"Erreur création {role}");

                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine(error.Description);
                    }
                }
            }
            else
            {
                Console.WriteLine($"Existe déjà : {role}");
            }
        }
    }
}