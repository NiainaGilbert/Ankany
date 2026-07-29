// Ankany.Shared/Models/Dtos/Auth/RegisterRequest.cs
namespace Ankany.Shared.Models.Dtos.Auth;

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // "Logistique", "Professeur", "ReprésentantEleve"
}