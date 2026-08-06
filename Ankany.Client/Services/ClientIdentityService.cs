using System.Net.Http.Json;
using Ankany.Application.Services.Interfaces;
using Ankany.Application.Common;
using Ankany.Shared.Models.Dtos.Auth;

namespace Ankany.Client.Services;

public class ClientIdentityService : IIdentityService
{
    private readonly HttpClient _httpClient;

    public ClientIdentityService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        var request = new LoginRequest { Email = email, Password = password };
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
        
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (result != null && result.Succeeded)
            {
                return AuthResult.Success(result.UserId ?? string.Empty, result.Token ?? string.Empty);
            }
            return AuthResult.Failure(result?.Errors?.ToArray() ?? ["Login failed."]);
        }
        
        return AuthResult.Failure("Invalid login attempt.");
    }

    public async Task<AuthResult> RegisterAsync(string email, string password, string role)
    {
        var request = new RegisterRequest { Email = email, Password = password, Role = role };
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);
        
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (result != null && result.Succeeded)
            {
                return AuthResult.Success(result.UserId ?? string.Empty, result.Token ?? string.Empty);
            }
            return AuthResult.Failure(result?.Errors?.ToArray() ?? ["Registration failed."]);
        }

        return AuthResult.Failure("Registration failed.");
    }

    public Task<bool> IsInRoleAsync(Guid userId, string role)
    {
        throw new NotImplementedException("Role checks should be handled via AuthenticationStateProvider on the client.");
    }

    public Task<IList<string>> GetRolesAsync(Guid userId)
    {
        throw new NotImplementedException("Role extraction should be handled via JWT claims on the client.");
    }
}
