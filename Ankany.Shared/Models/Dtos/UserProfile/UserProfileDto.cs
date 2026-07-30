// Ankany.Shared/Models/Dtos/Users/UserProfileDto.cs
namespace Ankany.Shared.Models.Dtos.Users;

public class UserProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public List<string> Roles { get; set; } = [];
}