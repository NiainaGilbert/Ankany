// Ankany.Infrastructure/Identity/IdentityService.cs
using Ankany.Application.Common;
using Ankany.Application.Entities;
using Ankany.Application.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Ankany.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGeneratorService _jwtTokenGenerator;

    public IdentityService(UserManager<ApplicationUser> userManager, IJwtTokenGeneratorService jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            return AuthResult.Failure("Utilisateur introuvable.");

        if (!user.CompteActif)
            return AuthResult.Failure("Compte désactivé.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!passwordValid)
            return AuthResult.Failure("Email ou mot de passe invalide.");

        var token = await _jwtTokenGenerator.GenerateTokenAsync(user);

        return AuthResult.Success(user.Id.ToString(), token);
    }

    public async Task<AuthResult> RegisterAsync(string email, string password, string role)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            CompteActif = true,
            DateCreation = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            return AuthResult.Failure(result.Errors.Select(e => e.Description).ToArray());

        await _userManager.AddToRoleAsync(user, role);

        var token = await _jwtTokenGenerator.GenerateTokenAsync(user);

        return AuthResult.Success(user.Id.ToString(), token);
    }

    public async Task<bool> IsInRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null) return false;

        return await _userManager.IsInRoleAsync(user, role);
    }

    public async Task<IList<string>> GetRolesAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null) return [];

        return await _userManager.GetRolesAsync(user);
    }
}