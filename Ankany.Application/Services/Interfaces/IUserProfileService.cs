// Ankany.Application/Interfaces/IUserProfileService.cs
using Ankany.Application.Common;
using Ankany.Shared.Models.Dtos.Users;

namespace Ankany.Application.Services.Interfaces;

public interface IUserProfileService
{
    Task<UserProfileDto?> GetProfileAsync(Guid userId);
    Task<bool> UpdateProfileAsync(Guid userId, UserProfileUpdateDto dto);
    Task<ServiceResult<bool>> ChangePasswordAsync(Guid userId, ChangePasswordDto dto);
}