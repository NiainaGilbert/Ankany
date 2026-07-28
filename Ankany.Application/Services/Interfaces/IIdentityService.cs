// Ankany.Application/Services/Interfaces/IIdentityService.cs
using Ankany.Application.Common;

namespace Ankany.Application.Services.Interfaces;

public interface IIdentityService
{
    Task<AuthResult> LoginAsync(string email, string password);
    Task<AuthResult> RegisterAsync(string email, string password, string role);
    Task LogoutAsync();
    Task<bool> IsInRoleAsync(Guid userId, string role);
    Task<IList<string>> GetRolesAsync(Guid userId);
}