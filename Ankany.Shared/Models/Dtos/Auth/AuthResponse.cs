// Ankany.Shared/Models/Dtos/Auth/AuthResponse.cs
namespace Ankany.Shared.Models.Dtos.Auth;

public class AuthResponse
{
    public bool Succeeded { get; set; }
    public string? UserId { get; set; }
    public string? Token { get; set; }
    public IEnumerable<string> Errors { get; set; } = [];
}