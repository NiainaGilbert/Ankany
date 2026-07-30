// Ankany.Shared/Models/Dtos/Users/ChangePasswordDto.cs
namespace Ankany.Shared.Models.Dtos.Users;

public class ChangePasswordDto
{
    public string AncienMotDePasse { get; set; } = string.Empty;
    public string NouveauMotDePasse { get; set; } = string.Empty;
}