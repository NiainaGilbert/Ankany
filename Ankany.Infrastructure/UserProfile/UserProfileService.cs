// Ankany.Infrastructure/Services/UserProfileService.cs
using Ankany.Application.Common;
using Ankany.Application.Entities;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Users;
using Microsoft.AspNetCore.Identity;

namespace Ankany.Infrastructure.UserProfile;

public class UserProfileService : IUserProfileService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserProfileService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserProfileDto?> GetProfileAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null) return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new UserProfileDto
        {
            Id = user.Id.ToString(),
            Nom = user.Nom,
            Email = user.Email ?? string.Empty,
            Telephone = user.Telephone,
            Roles = roles.ToList()
        };
    }

    public async Task<bool> UpdateProfileAsync(Guid userId, UserProfileUpdateDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null) return false;

        user.Nom = dto.Nom;
        user.Telephone = dto.Telephone;

        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    public async Task<ServiceResult<bool>> ChangePasswordAsync(Guid userId, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return ServiceResult<bool>.Failure("Utilisateur introuvable.");

        var result = await _userManager.ChangePasswordAsync(user, dto.AncienMotDePasse, dto.NouveauMotDePasse);

        return result.Succeeded
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.Failure(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}