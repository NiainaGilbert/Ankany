// Ankany.Shared/Models/Dtos/Users/UserProfileUpdateDto.cs
namespace Ankany.Shared.Models.Dtos.Users;

public class UserProfileUpdateDto
{
    public string Nom { get; set; } = string.Empty;
    public string? Telephone { get; set; }
}